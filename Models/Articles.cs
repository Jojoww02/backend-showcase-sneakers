using System.ComponentModel.DataAnnotations;

namespace BackendShowcaseSneakers.Models;

public class Article
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public byte[] ThumbnailData { get; set; } = Array.Empty<byte>();

    [Required]
    [MaxLength(100)]
    public string ThumbnailContentType { get; set; } = "application/octet-stream";

    [Required]
    public string Content { get; set; } = string.Empty;

    public int ReadCount { get; set; } = 0;

    public int ReadingTime { get; set; } = 0;

    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}