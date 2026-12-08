using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record UnusedAccessFindingsStatistics
{
    /// <summary>
    /// A list of details about the total number of findings for each type of unused access for the analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unusedAccessTypeStatistics")]
    public IReadOnlyList<UnusedAccessTypeStatistics>? UnusedAccessTypeStatistics { get; init; }

    /// <summary>
    /// A list of one to ten Amazon Web Services accounts that have the most active findings for the unused access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topAccounts")]
    public IReadOnlyList<FindingAggregationAccountDetails>? TopAccounts { get; init; }

    /// <summary>
    /// The total number of active findings for the unused access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalActiveFindings")]
    public int? TotalActiveFindings { get; init; }

    /// <summary>
    /// The total number of archived findings for the unused access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalArchivedFindings")]
    public int? TotalArchivedFindings { get; init; }

    /// <summary>
    /// The total number of resolved findings for the unused access analyzer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalResolvedFindings")]
    public int? TotalResolvedFindings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UnusedAccessFindingsStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UnusedAccessTypeStatistics.ValueEquals(other.UnusedAccessTypeStatistics)
            && TopAccounts.ValueEquals(other.TopAccounts)
            && TotalActiveFindings.ValueEquals(other.TotalActiveFindings)
            && TotalArchivedFindings.ValueEquals(other.TotalArchivedFindings)
            && TotalResolvedFindings.ValueEquals(other.TotalResolvedFindings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UnusedAccessTypeStatistics);
        hash.AddValue(TopAccounts);
        hash.AddValue(TotalActiveFindings);
        hash.AddValue(TotalArchivedFindings);
        hash.AddValue(TotalResolvedFindings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
