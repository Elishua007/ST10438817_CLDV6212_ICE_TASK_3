using System;
using Azure.Data.Tables;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FakeFunction;

public class QueueTrigger
{
    private readonly ILogger<QueueTrigger> _logger;

    public QueueTrigger(ILogger<QueueTrigger> logger)
    {
        _logger = logger;
    }

    [Function(nameof(QueueTrigger))]
    public void Run(
        [QueueTrigger("myqueue-items", Connection = "ConnectionString")] QueueMessage message
    )
    {
        _logger.LogInformation(
            "C# Queue trigger function processed: {messageText}",
            message.MessageText
        );

        string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

        TableServiceClient serviceClient = new TableServiceClient(connectionString);
        TableClient tableClient = serviceClient.GetTableClient("MyQueueTable");

        tableClient.CreateIfNotExists();

        var entity = new TableEntity(
            partitionKey: "QueueMessages",
            rowKey: Guid.NewGuid().ToString()
        )
        {
            { "Message", message.MessageText },
            { "CreatedAt", DateTime.UtcNow },
        };

        tableClient.AddEntity(entity);

        _logger.LogInformation("Message successfully written to Azure Table Storage.");
    }
}
