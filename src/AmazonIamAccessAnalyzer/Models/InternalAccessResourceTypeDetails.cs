using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record InternalAccessResourceTypeDetails
{
    /// <summary>
    /// The total number of active findings for the resource type in the internal access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalActiveFindings")]
    public int? TotalActiveFindings { get; init; }

    /// <summary>
    /// The total number of resolved findings for the resource type in the internal access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalResolvedFindings")]
    public int? TotalResolvedFindings { get; init; }

    /// <summary>
    /// The total number of archived findings for the resource type in the internal access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalArchivedFindings")]
    public int? TotalArchivedFindings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
