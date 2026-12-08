using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record ListAnalyzedResourcesResponse
{
    /// <summary>
    /// A list of resources that were analyzed.
    /// </summary>
    [JsonPropertyName("analyzedResources")]
    public required IReadOnlyList<AnalyzedResourceSummary> AnalyzedResources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAnalyzedResourcesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalyzedResources.ValueEquals(other.AnalyzedResources)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalyzedResources);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
