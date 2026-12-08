using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record Findingv2Request
{
    /// <summary>
    /// The ARN of the analyzer to retrieve findings from.
    /// </summary>
    [JsonPropertyName("analyzerArn")]
    public required string AnalyzerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A filter to match for the findings to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public IReadOnlyDictionary<string, Criterion>? Filter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort")]
    public SortCriteria? Sort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Findingv2Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalyzerArn.ValueEquals(other.AnalyzerArn)
            && Filter.ValueEquals(other.Filter)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && Sort.ValueEquals(other.Sort)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalyzerArn);
        hash.AddValue(Filter);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(Sort);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
