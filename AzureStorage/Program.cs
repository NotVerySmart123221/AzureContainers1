using Azure.Storage.Blobs;
using Azure.Data.Tables;
using Azure.Storage.Queues;

namespace AzureApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var conn = builder.Configuration.GetSection("AzureStorage")["ConnectionString"];

            builder.Services.AddSingleton(new BlobServiceClient(conn));
            builder.Services.AddSingleton(new TableServiceClient(conn));
            builder.Services.AddSingleton(new QueueServiceClient(conn));

            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapControllers();
            app.Run();
        }
    }
}