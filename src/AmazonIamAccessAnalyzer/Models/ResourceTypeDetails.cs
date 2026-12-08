using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record ResourceTypeDetails
{
    /// <summary>
    /// The total number of active public findings for the resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalActivePublic")]
    public int? TotalActivePublic { get; init; }

    /// <summary>
    /// The total number of active cross-account findings for the resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalActiveCrossAccount")]
    public int? TotalActiveCrossAccount { get; init; }

    /// <summary>
    /// The total number of active errors for the resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalActiveErrors")]
    public int? TotalActiveErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
