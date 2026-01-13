using BackendShowcaseSneakers.Data;
using BackendShowcaseSneakers.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace BackendShowcaseSneakers.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GalleryController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public GalleryController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Upload([FromForm] BackendShowcaseSneakers.Models.Dto.UploadImageDto dto)
    {
        var image = dto.Image;
        if (image == null || image.Length == 0)
            return BadRequest(new { message = "File gambar wajib diupload." });

        if (image.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "Ukuran maksimal 10MB." });

        if (string.IsNullOrWhiteSpace(image.ContentType) ||
            !image.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Hanya menerima file gambar (image/*)." });

        byte[] bytes;
        await using (var ms = new MemoryStream())
        {
            await image.CopyToAsync(ms);
            bytes = ms.ToArray();
        }

        var entity = new GalleryImage
        {
            FileName = image.FileName,
            ContentType = image.ContentType,
            Data = bytes,
            CreatedAt = DateTime.UtcNow
        };

        _context.GalleryImages.Add(entity);
        await _context.SaveChangesAsync();

        var url = $"/api/Gallery/{entity.Id}";

        return Ok(new
        {
            id = entity.Id,
            fileName = entity.FileName,
            contentType = entity.ContentType,
            size = bytes.Length,
            url
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _context.GalleryImages
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new
            {
                g.Id,
                g.FileName,
                g.ContentType,
                g.CreatedAt,
                url = "/api/Gallery/" + g.Id
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var img = await _context.GalleryImages.FindAsync(id);
        if (img == null)
            return NotFound(new { message = "Gambar tidak ditemukan." });

        return File(img.Data, img.ContentType);
    }
}