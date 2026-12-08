using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record SqsQueueConfiguration
{
    /// <summary>
    /// The proposed resource policy for the Amazon SQS queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queuePolicy")]
    public string? QueuePolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
