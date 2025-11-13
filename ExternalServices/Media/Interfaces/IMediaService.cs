using CloudinaryDotNet.Actions;

namespace RealTimeCollaborativeApp.ExternalServices.Media.Interfaces;

public interface IMediaService
{
    Task<(string Url, string PublicId)?> UploadImageAsync(IFormFile file, string folder = "", List<string>? tags = null);
    string GetImageUrl(string publicId, int width, int height, string crop = "fill");
    Task<bool> DeleteImageAsync(string publicId);
}
