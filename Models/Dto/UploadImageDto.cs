using Microsoft.AspNetCore.Http;

namespace BackendShowcaseSneakers.Models.Dto;

public class UploadImageDto
{
    public IFormFile Image { get; set; } = default!;
}