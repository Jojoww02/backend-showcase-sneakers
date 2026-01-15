using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace BackendShowcaseSneakers.Models.Dto;

public class CreateArticleDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public IFormFile Thumbnail { get; set; } = default!;

    [Required]
    public string Content { get; set; } = string.Empty;
}