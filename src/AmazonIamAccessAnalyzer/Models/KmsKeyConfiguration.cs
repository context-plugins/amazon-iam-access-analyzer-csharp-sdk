using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record KmsKeyConfiguration
{
    /// <summary>
    /// Resource policy configuration for the KMS key. The only valid value for the name of the key policy is default. For more information, see Default key policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyPolicies")]
    public IReadOnlyDictionary<string, string>? KeyPolicies
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of proposed grant configurations for the KMS key. If the proposed grant configuration is for an existing key, the access preview uses the proposed list of grant configurations in place of the existing grants. Otherwise, the access preview uses the existing grants for the key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grants")]
    public IReadOnlyList<KmsGrantConfiguration>? Grants { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KmsKeyConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyPolicies.ValueEquals(other.KeyPolicies)
            && Grants.ValueEquals(other.Grants)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyPolicies);
        hash.AddValue(Grants);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
