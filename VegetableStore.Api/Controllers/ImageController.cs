using Microsoft.AspNetCore.Mvc;

namespace VegetableStore.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ImagesController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public ImagesController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please select an image.");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
            return BadRequest("Only JPG, PNG and WEBP images are allowed.");

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest("Image size must not exceed 5 MB.");

        var webRootPath = _environment.WebRootPath
    ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

        var imagesFolder = Path.Combine(webRootPath, "Images");

        Directory.CreateDirectory(imagesFolder);

        Directory.CreateDirectory(imagesFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";

        var filePath = Path.Combine(imagesFolder, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var imageUrl = $"/images/{fileName}";

        return Ok(new { imageUrl });
    }
}