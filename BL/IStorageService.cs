using Microsoft.AspNetCore.Http;

namespace IP.BL;

public interface IStorageService
{
    Task<string> UploadAsync(IFormFile file);
    string GetUrl(string fileName);

}