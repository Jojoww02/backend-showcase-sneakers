using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendShowcaseSneakers.Data;
using BackendShowcaseSneakers.Models;

namespace BackendShowcaseSneakers.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SneakersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SneakersController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Mendapatkan semua sneakers
    /// </summary>
    /// <returns>List of sneakers</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<Sneaker>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Sneaker>>> GetSneakers()
    {
        return await _context.Sneakers.ToListAsync();
    }

    /// <summary>
    /// Mendapatkan sneaker berdasarkan ID
    /// </summary>
    /// <param name="id">ID sneaker</param>
    /// <returns>Sneaker object</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Sneaker), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Sneaker>> GetSneaker(int id)
    {
        var sneaker = await _context.Sneakers.FindAsync(id);

        if (sneaker == null)
        {
            return NotFound(new { message = $"Sneaker dengan ID {id} tidak ditemukan" });
        }

        return sneaker;
    }

    /// <summary>
    /// Membuat sneaker baru
    /// </summary>
    /// <param name="sneaker">Data sneaker baru</param>
    /// <returns>Created sneaker</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Sneaker), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Sneaker>> CreateSneaker(Sneaker sneaker)
    {
        sneaker.CreatedAt = DateTime.UtcNow;
        _context.Sneakers.Add(sneaker);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSneaker), new { id = sneaker.Id }, sneaker);
    }

    /// <summary>
    /// Mengupdate sneaker yang sudah ada
    /// </summary>
    /// <param name="id">ID sneaker</param>
    /// <param name="sneaker">Data sneaker yang diupdate</param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSneaker(int id, Sneaker sneaker)
    {
        if (id != sneaker.Id)
        {
            return BadRequest(new { message = "ID tidak sesuai" });
        }

        var existingSneaker = await _context.Sneakers.FindAsync(id);
        if (existingSneaker == null)
        {
            return NotFound(new { message = $"Sneaker dengan ID {id} tidak ditemukan" });
        }

        existingSneaker.Name = sneaker.Name;
        existingSneaker.Brand = sneaker.Brand;
        existingSneaker.Description = sneaker.Description;
        existingSneaker.Price = sneaker.Price;
        existingSneaker.Size = sneaker.Size;
        existingSneaker.Color = sneaker.Color;
        existingSneaker.Stock = sneaker.Stock;
        existingSneaker.ImageUrl = sneaker.ImageUrl;
        existingSneaker.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SneakerExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Menghapus sneaker
    /// </summary>
    /// <param name="id">ID sneaker</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSneaker(int id)
    {
        var sneaker = await _context.Sneakers.FindAsync(id);
        if (sneaker == null)
        {
            return NotFound(new { message = $"Sneaker dengan ID {id} tidak ditemukan" });
        }

        _context.Sneakers.Remove(sneaker);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SneakerExists(int id)
    {
        return _context.Sneakers.Any(e => e.Id == id);
    }
}

