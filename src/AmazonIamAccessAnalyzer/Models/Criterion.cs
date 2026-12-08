using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record Criterion
{
    /// <summary>
    /// An "equals" operator to match for the filter used to create the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eq")]
    public IReadOnlyList<string>? Eq { get; init; }

    /// <summary>
    /// A "not equals" operator to match for the filter used to create the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("neq")]
    public IReadOnlyList<string>? Neq { get; init; }

    /// <summary>
    /// A "contains" operator to match for the filter used to create the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contains")]
    public IReadOnlyList<string>? Contains { get; init; }

    /// <summary>
    /// An "exists" operator to match for the filter used to create the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exists")]
    public bool? Exists { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Criterion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Eq.ValueEquals(other.Eq)
            && Neq.ValueEquals(other.Neq)
            && Contains.ValueEquals(other.Contains)
            && Exists.ValueEquals(other.Exists)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Eq);
        hash.AddValue(Neq);
        hash.AddValue(Contains);
        hash.AddValue(Exists);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
