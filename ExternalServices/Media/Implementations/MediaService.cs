using CloudinaryDotNet.Actions;
using CloudinaryDotNet;
using RealTimeCollaborativeApp.ExternalServices.Media.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace RealTimeCollaborativeApp.ExternalServices.Media.Implementations;

public class MediaService : IMediaService
{
    private readonly Cloudinary _cloudinary;
    private readonly ILogger<ExternalServiceManager> _logger;

    public MediaService(Cloudinary cloudinary, ILogger<ExternalServiceManager> logger)
    {
        _cloudinary = cloudinary;
        _logger = logger;
    }

    public async Task<(string Url, string PublicId)?> UploadImageAsync(IFormFile file, string folder = "", List<string>? tags = null)
    {
        if (file.Length <= 0) return null;

        await using var stream = file.OpenReadStream();

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = folder,
            Tags = tags != null ? string.Join(",", tags) : null,
            UseFilename = true,
            UniqueFilename = false,
            Overwrite = true,
        };

        var result = await _cloudinary.UploadAsync(uploadParams);

        if (result.StatusCode != System.Net.HttpStatusCode.OK)
            return null;

        return (result.SecureUrl.ToString(), result.PublicId);
    }

    public string GetImageUrl(string publicId, int width, int height, string crop = "fill")
    {
        return _cloudinary.Api.UrlImgUp
            .Transform(new Transformation().Width(width).Height(height).Crop(crop))
            .BuildUrl(publicId);
    }

    public async Task<bool> DeleteImageAsync(string publicId)
    {
        var deletionResult = await _cloudinary.DestroyAsync(new DeletionParams(publicId));
        return deletionResult.Result == "ok";
    }
}


//[ApiController]
//[Route("api/[controller]")]
//public class MediaController : ControllerBase
//{
//    private readonly MediaService _mediaService;

//    public MediaController(MediaService mediaService)
//    {
//        _mediaService = mediaService;
//    }

//    [HttpPost("upload")]
//    public async Task<IActionResult> Upload(IFormFile file)
//    {
//        if (file == null) return BadRequest("No file provided.");

//        var result = await _mediaService.UploadImageAsync(file);
//        if (result == null || result.StatusCode != System.Net.HttpStatusCode.OK)
//            return StatusCode(500, "Upload failed.");

//        return Ok(new { url = result.SecureUrl.ToString() });
//    }
//}
