using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record ExternalAccessFindingsStatistics
{
    /// <summary>
    /// The total number of active cross-account and public findings for each resource type of the specified external access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceTypeStatistics")]
    public IReadOnlyDictionary<string, ResourceTypeDetails>? ResourceTypeStatistics
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of active findings for the specified external access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalActiveFindings")]
    public int? TotalActiveFindings { get; init; }

    /// <summary>
    /// The number of archived findings for the specified external access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalArchivedFindings")]
    public int? TotalArchivedFindings { get; init; }

    /// <summary>
    /// The number of resolved findings for the specified external access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalResolvedFindings")]
    public int? TotalResolvedFindings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExternalAccessFindingsStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceTypeStatistics.ValueEquals(other.ResourceTypeStatistics)
            && TotalActiveFindings.ValueEquals(other.TotalActiveFindings)
            && TotalArchivedFindings.ValueEquals(other.TotalArchivedFindings)
            && TotalResolvedFindings.ValueEquals(other.TotalResolvedFindings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceTypeStatistics);
        hash.AddValue(TotalActiveFindings);
        hash.AddValue(TotalArchivedFindings);
        hash.AddValue(TotalResolvedFindings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
