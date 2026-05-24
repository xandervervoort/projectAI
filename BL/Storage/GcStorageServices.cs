using Google.Cloud.Storage.V1;
using Microsoft.AspNetCore.Http;

namespace IP.BL.Storage;

public class GcsStorageService : IStorageService
{
    private readonly string _bucketName = "theclub-static";
    public async Task<string> UploadAsync(IFormFile file)
    {
        try
        {
            var storageClient = StorageClient.Create();

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            await using var stream = file.OpenReadStream();

            await storageClient.UploadObjectAsync(
                _bucketName,
                fileName,
                file.ContentType,
                stream
            );

            Console.WriteLine("UPLOAD OK: " + fileName);

            return $"https://storage.googleapis.com/{_bucketName}/{fileName}";
        }
        catch (Exception ex)
        {
            Console.WriteLine("UPLOAD FAILED: " + ex.Message);
            throw;
        }
    }
    public string GetUrl(string fileName)
    {
        if (fileName.StartsWith("http"))
        {
            return fileName;
        }

        return $"https://storage.googleapis.com/{_bucketName}/{fileName}";
    }
}