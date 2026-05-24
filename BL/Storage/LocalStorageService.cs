using Microsoft.AspNetCore.Http;

namespace IP.BL.Storage;

public class LocalStorageService : IStorageService
{
    public async Task<string> UploadAsync(IFormFile file)
    {
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine("wwwroot/uploads", fileName);

        await using var stream = new FileStream(path, FileMode.Create);
        await file.CopyToAsync(stream);

        return "/uploads/" + fileName;
    }

    public string GetUrl(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return null;
        
        if (fileName.StartsWith("/uploads/"))
        {
            return fileName;
        }

        return "/uploads/" + fileName;
    }
}