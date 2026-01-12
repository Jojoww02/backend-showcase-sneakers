using System.ComponentModel.DataAnnotations;

namespace BackendShowcaseSneakers.Models.Dto;

public class ForgotPasswordDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}