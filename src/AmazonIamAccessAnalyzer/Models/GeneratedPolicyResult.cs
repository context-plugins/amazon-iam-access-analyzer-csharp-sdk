using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record GeneratedPolicyResult
{
    [JsonPropertyName("properties")]
    public required GeneratedPolicyProperties Properties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The text to use as the content for the new policy. The policy is created using the CreatePolicy action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedPolicies")]
    public IReadOnlyList<GeneratedPolicy>? GeneratedPolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GeneratedPolicyResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Properties.ValueEquals(other.Properties)
            && GeneratedPolicies.ValueEquals(other.GeneratedPolicies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Properties);
        hash.AddValue(GeneratedPolicies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
