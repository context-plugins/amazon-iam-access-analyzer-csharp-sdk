using System;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record AnalyzerFindingsStatisticsRequest
{
    /// <summary>
    /// The ARN of the analyzer used to generate the statistics.
    /// </summary>
    [JsonPropertyName("analyzerArn")]
    public required string AnalyzerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
