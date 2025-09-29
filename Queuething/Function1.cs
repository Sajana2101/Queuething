using System;
using Azure.Data.Tables;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using FunctionApp1.Models;

namespace FunctionApp1
{
    public class Function1
    {
        private readonly ILogger<Function1> _logger;
        private readonly TableClient _tableClient;


        public Function1(ILogger<Function1> logger)
        {
            _logger = logger;

            string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            _tableClient = new TableClient(connectionString, "MyEntityTable");
            _tableClient.CreateIfNotExists();
        }

        [Function(nameof(Function1))]
        public void Run(
            [QueueTrigger("myqueue-items", Connection = "AzureWebJobsStorage")] QueueMessage message)
        {

            _logger.LogInformation("Queue trigger received: {msg}", message.MessageText);

            var parts = message.MessageText.Split('|', StringSplitOptions.RemoveEmptyEntries);

            var entity = new MyEntity
            {
                PartitionKey = "MyPartition",
                RowKey = Guid.NewGuid().ToString(),
                MessageContent = parts.Length > 0 ? parts[0] : string.Empty,
                SomeOtherPart = parts.Length > 1 ? parts[1] : string.Empty
            };

            _tableClient.AddEntity(entity);

            _logger.LogInformation("Entity written with RowKey {rk}", entity.RowKey);
        }
    }
}