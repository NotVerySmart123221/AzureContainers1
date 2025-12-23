using Microsoft.AspNetCore.Mvc;
using Azure.Data.Tables;
using AzureStorageApi.Models;

namespace AzureStorageApi.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class TablesController : ControllerBase
    {
        private readonly TableServiceClient _client;

        public TablesController(TableServiceClient client) => _client = client;

        [HttpPost]
        public async Task<object> Add(Student student)
        {
            var table = _client.GetTableClient("students");
            await table.CreateIfNotExistsAsync();
            await table.AddEntityAsync(student);
            return new { status = "done" };
        }

        [HttpGet]
        public async Task<List<Student>> GetAll()
        {
            var table = _client.GetTableClient("students");
            await table.CreateIfNotExistsAsync();
            var result = table.Query<Student>().ToList();
            return result;
        }
    }
}