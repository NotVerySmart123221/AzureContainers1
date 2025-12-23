using Microsoft.AspNetCore.Mvc;
using Azure.Storage.Queues;

namespace AzureStorageApi.Controllers
{
    [ApiController]
    [Route("api/queue")]
    public class QueuesController : ControllerBase
    {
        private readonly QueueServiceClient _client;

        public QueuesController(QueueServiceClient client) => _client = client;

        [HttpPost]
        public async Task<object> Send(string text)
        {
            var queue = _client.GetQueueClient("messages");
            await queue.CreateIfNotExistsAsync();
            await queue.SendMessageAsync(text);
            return new { status = "done" };
        }

        [HttpGet]
        public async Task<object> Receive()
        {
            var queue = _client.GetQueueClient("messages");
            var msg = await queue.ReceiveMessageAsync();
            if (msg.Value == null) return Ok("queue is empty");

            await queue.DeleteMessageAsync(msg.Value.MessageId, msg.Value.PopReceipt);
            return new { status = "done", content = msg.Value.Body.ToString() };
        }
    }
}