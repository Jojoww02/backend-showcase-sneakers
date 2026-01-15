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

        int readingTime = 0;
        if (!string.IsNullOrWhiteSpace(dto.Content))
        {
            var wordCount = dto.Content.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            readingTime = (int)Math.Ceiling(wordCount / 200.0);
            if (readingTime < 1) readingTime = 1;
        }

        var article = new Article
        {
            Title = dto.Title,
            Category = dto.Category,
            ThumbnailData = thumbnailBytes,
            ThumbnailContentType = dto.Thumbnail.ContentType,
            Content = dto.Content,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow,
            ReadingTime = readingTime
        };

        _context.Articles.Add(article);
        await _context.SaveChangesAsync();

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var thumbnailUrl = $"{baseUrl}/api/articles/{article.Id}/thumbnail.jpeg";

        return Ok(new
        {
            message = "Artikel berhasil dibuat.",
            article = new
            {
                article.Id,
                article.Title,
                article.Category,
                ThumbnailUrl = thumbnailUrl,
                article.Content,
                article.ReadCount,
                article.ReadingTime,
                article.CreatedAt,
                article.CreatedByUserId
            }
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? id)
    {
        var query = _context.Articles
            .Include(a => a.CreatedByUser)
            .AsQueryable();

        if (id.HasValue)
        {
            query = query.Where(a => a.Id == id.Value);
        }

        var list = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new
            {
                a.Id,
                a.Title,
                a.Category,
                ThumbnailUrl = $"{Request.Scheme}://{Request.Host}/api/articles/{a.Id}/thumbnail.jpeg",
                a.Content,
                a.ReadCount,
                a.ReadingTime,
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
    [HttpGet("{id:int}/thumbnail.jpeg")]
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

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var article = await _context.Articles
            .Include(a => a.CreatedByUser)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (article == null)
        {
            return NotFound(new { message = "Artikel tidak ditemukan." });
        }

        article.ReadCount++;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            article.Id,
            article.Title,
            article.Category,
            ThumbnailUrl = $"{Request.Scheme}://{Request.Host}/api/articles/{article.Id}/thumbnail.jpeg",
            article.Content,
            article.ReadCount,
            article.ReadingTime,
            article.CreatedAt,
            article.UpdatedAt,
            CreatedBy = new
            {
                article.CreatedByUserId,
                Name = article.CreatedByUser != null ? article.CreatedByUser.FullName : null,
                Email = article.CreatedByUser != null ? article.CreatedByUser.Email : null
            }
        });
    }
}