using System;
using Azure;
using Azure.Data.Tables;

namespace FunctionApp1.Models
{
    public class MyEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = default!;
        public string RowKey { get; set; } = default!;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string MessageContent { get; set; } = string.Empty;
        public string SomeOtherPart { get; set; } = string.Empty;
    }
}