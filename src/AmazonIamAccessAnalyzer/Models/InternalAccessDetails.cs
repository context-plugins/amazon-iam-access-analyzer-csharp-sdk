using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record InternalAccessDetails
{
    /// <summary>
    /// The action in the analyzed policy statement that has internal access permission to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public IReadOnlyList<string>? Action { get; init; }

    /// <summary>
    /// The condition in the analyzed policy statement that resulted in an internal access finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition")]
    public IReadOnlyDictionary<string, string>? Condition
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The principal that has access to a resource within the internal environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principal")]
    public IReadOnlyDictionary<string, string>? Principal
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Web Services account ID that owns the principal identified in the internal access finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principalOwnerAccount")]
    public string? PrincipalOwnerAccount { get; init; }

    /// <summary>
    /// The type of internal access identified in the finding. This indicates how the access is granted within your Amazon Web Services environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessType")]
    public string? AccessType { get; init; }

    /// <summary>
    /// The type of principal identified in the internal access finding, such as IAM role or IAM user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principalType")]
    public string? PrincipalType { get; init; }

    /// <summary>
    /// The sources of the internal access finding. This indicates how the access that generated the finding is granted within your Amazon Web Services environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<FindingSource>? Sources { get; init; }

    /// <summary>
    /// The type of restriction applied to the finding by the resource owner with an Organizations resource control policy (RCP). APPLICABLE: There is an RCP present in the organization but IAM Access Analyzer does not include it in the evaluation of effective permissions. For example, if s3:DeleteObject is blocked by the RCP and the restriction is APPLICABLE, then s3:DeleteObject would still be included in the list of actions for the finding. Only applicable to internal access findings with the account as the zone of trust. FAILED_TO_EVALUATE_RCP: There was an error evaluating the RCP. NOT_APPLICABLE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceControlPolicyRestriction")]
    public string? ResourceControlPolicyRestriction { get; init; }

    /// <summary>
    /// The type of restriction applied to the finding by an Organizations service control policy (SCP). APPLICABLE: There is an SCP present in the organization but IAM Access Analyzer does not include it in the evaluation of effective permissions. Only applicable to internal access findings with the account as the zone of trust. FAILED_TO_EVALUATE_SCP: There was an error evaluating the SCP. NOT_APPLICABLE: There was no SCP present in the organization. For internal access findings with the account as the zone of trust, NOT_APPLICABLE could also indicate that there was no SCP applicable to the principa
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceControlPolicyRestriction")]
    public string? ServiceControlPolicyRestriction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InternalAccessDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Condition.ValueEquals(other.Condition)
            && Principal.ValueEquals(other.Principal)
            && PrincipalOwnerAccount.ValueEquals(other.PrincipalOwnerAccount)
            && AccessType.ValueEquals(other.AccessType)
            && PrincipalType.ValueEquals(other.PrincipalType)
            && Sources.ValueEquals(other.Sources)
            && ResourceControlPolicyRestriction.ValueEquals(other.ResourceControlPolicyRestriction)
            && ServiceControlPolicyRestriction.ValueEquals(other.ServiceControlPolicyRestriction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Condition);
        hash.AddValue(Principal);
        hash.AddValue(PrincipalOwnerAccount);
        hash.AddValue(AccessType);
        hash.AddValue(PrincipalType);
        hash.AddValue(Sources);
        hash.AddValue(ResourceControlPolicyRestriction);
        hash.AddValue(ServiceControlPolicyRestriction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
