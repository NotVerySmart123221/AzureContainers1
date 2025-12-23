using Microsoft.AspNetCore.Mvc;
using Azure.Storage.Blobs;

namespace AzureStorageApi.Controllers
{
    [ApiController]
    [Route("api/blobs")]
    public class BlobsController : ControllerBase
    {
        private readonly BlobServiceClient _client;

        public BlobsController(BlobServiceClient client) => _client = client;

        [HttpPost("upload")]
        public async Task<object> Upload(IFormFile file)
        {
            var container = _client.GetBlobContainerClient("files");
            await container.CreateIfNotExistsAsync();
            var blob = container.GetBlobClient(file.FileName);
            await blob.UploadAsync(file.OpenReadStream(), true);
            return new { status = "done", name = file.FileName };
        }

        [HttpGet]
        public async Task<List<string>> GetAll()
        {
            var container = _client.GetBlobContainerClient("files");
            var files = new List<string>();
            if (await container.ExistsAsync())
            {
                await foreach (var b in container.GetBlobsAsync()) files.Add(b.Name);
            }
            return files;
        }
    }
}