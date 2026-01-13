using System.Security.Claims;
using BackendShowcaseSneakers.Data;
using BackendShowcaseSneakers.Models;
using BackendShowcaseSneakers.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendShowcaseSneakers.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ArticlesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ArticlesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromForm] CreateArticleDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new { message = "Token tidak valid." });
        }

        if (dto.Thumbnail == null || dto.Thumbnail.Length == 0)
        {
            return BadRequest(new { message = "Thumbnail wajib diupload." });
        }

        if (dto.Thumbnail.Length > 5 * 1024 * 1024)
        {
            return BadRequest(new { message = "Ukuran thumbnail maksimal 5MB." });
        }

        if (string.IsNullOrWhiteSpace(dto.Thumbnail.ContentType) || !dto.Thumbnail.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "Thumbnail harus berupa file gambar (image/*)." });
        }

        byte[] thumbnailBytes;
        await using (var ms = new MemoryStream())
        {
            await dto.Thumbnail.CopyToAsync(ms);
            thumbnailBytes = ms.ToArray();
        }

        var article = new Article
        {
            Title = dto.Title,
            ThumbnailData = thumbnailBytes,
            ThumbnailContentType = dto.Thumbnail.ContentType,
            Content = dto.Content,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Articles.Add(article);
        await _context.SaveChangesAsync();

        var thumbnailUrl = $"/api/Articles/{article.Id}/thumbnail";

        return Ok(new
        {
            message = "Artikel berhasil dibuat.",
            article = new
            {
                article.Id,
                article.Title,
                ThumbnailUrl = thumbnailUrl,
                article.Content,
                article.CreatedAt,
                article.CreatedByUserId
            }
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _context.Articles
            .Include(a => a.CreatedByUser)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new
            {
                a.Id,
                a.Title,
                ThumbnailUrl = "/api/Articles/" + a.Id + "/thumbnail",
                a.Content,
                a.CreatedAt,
                a.UpdatedAt,
                CreatedBy = new
                {
                    a.CreatedByUserId,
                    Name = a.CreatedByUser != null ? a.CreatedByUser.FullName : null,
                    Email = a.CreatedByUser != null ? a.CreatedByUser.Email : null
                }
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}/thumbnail")]
    public async Task<IActionResult> GetThumbnail([FromRoute] int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null)
        {
            return NotFound(new { message = "Artikel tidak ditemukan." });
        }

        if (article.ThumbnailData == null || article.ThumbnailData.Length == 0)
        {
            return NotFound(new { message = "Thumbnail tidak tersedia." });
        }

        return File(article.ThumbnailData, article.ThumbnailContentType);
    }
}