using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record KmsGrantConfiguration
{
    /// <summary>
    /// A list of operations that the grant permits.
    /// </summary>
    [JsonPropertyName("operations")]
    public required IReadOnlyList<string> Operations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The principal that is given permission to perform the operations that the grant permits.
    /// </summary>
    [JsonPropertyName("granteePrincipal")]
    public required string GranteePrincipal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The principal that is given permission to retire the grant by using RetireGrant operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retiringPrincipal")]
    public string? RetiringPrincipal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("constraints")]
    public KmsGrantConstraints? Constraints { get; init; }

    /// <summary>
    /// The Amazon Web Services account under which the grant was issued. The account is used to propose KMS grants issued by accounts other than the owner of the key.
    /// </summary>
    [JsonPropertyName("issuingAccount")]
    public required string IssuingAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KmsGrantConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Operations.ValueEquals(other.Operations)
            && GranteePrincipal.ValueEquals(other.GranteePrincipal)
            && RetiringPrincipal.ValueEquals(other.RetiringPrincipal)
            && Constraints.ValueEquals(other.Constraints)
            && IssuingAccount.ValueEquals(other.IssuingAccount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Operations);
        hash.AddValue(GranteePrincipal);
        hash.AddValue(RetiringPrincipal);
        hash.AddValue(Constraints);
        hash.AddValue(IssuingAccount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
