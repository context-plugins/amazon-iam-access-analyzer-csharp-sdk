using System;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record UnprocessableEntityExceptionError
{
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
