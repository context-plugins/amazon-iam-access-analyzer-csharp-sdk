using System;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record GetAnalyzerResponse
{
    [JsonPropertyName("analyzer")]
    public required AnalyzerSummary Analyzer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
