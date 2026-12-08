using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record Position
{
    /// <summary>
    /// The line of the position, starting from 1.
    /// </summary>
    [JsonPropertyName("line")]
    public required int Line { get; init; }

    /// <summary>
    /// The column of the position, starting from 0.
    /// </summary>
    [JsonPropertyName("column")]
    public required int Column { get; init; }

    /// <summary>
    /// The offset within the policy that corresponds to the position, starting from 0.
    /// </summary>
    [JsonPropertyName("offset")]
    public required int Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
