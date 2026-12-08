using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record ExternalAccessDetails
{
    /// <summary>
    /// The action in the analyzed policy statement that an external principal has permission to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public IReadOnlyList<string>? Action { get; init; }

    /// <summary>
    /// The condition in the analyzed policy statement that resulted in an external access finding.
    /// </summary>
    [JsonPropertyName("condition")]
    public required IReadOnlyDictionary<string, string> Condition
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies whether the external access finding is public.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPublic")]
    public bool? IsPublic { get; init; }

    /// <summary>
    /// The external principal that has access to a resource within the zone of trust.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principal")]
    public IReadOnlyDictionary<string, string>? Principal
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The sources of the external access finding. This indicates how the access that generated the finding is granted. It is populated for Amazon S3 bucket findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<FindingSource>? Sources { get; init; }

    /// <summary>
    /// The type of restriction applied to the finding by the resource owner with an Organizations resource control policy (RCP). APPLICABLE: There is an RCP present in the organization but IAM Access Analyzer does not include it in the evaluation of effective permissions. For example, if s3:DeleteObject is blocked by the RCP and the restriction is APPLICABLE, then s3:DeleteObject would still be included in the list of actions for the finding. FAILED_TO_EVALUATE_RCP: There was an error evaluating the RCP. NOT_APPLICABLE: There was no RCP present in the organization, or there was no RCP applicable to t
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceControlPolicyRestriction")]
    public string? ResourceControlPolicyRestriction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExternalAccessDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Condition.ValueEquals(other.Condition)
            && IsPublic.ValueEquals(other.IsPublic)
            && Principal.ValueEquals(other.Principal)
            && Sources.ValueEquals(other.Sources)
            && ResourceControlPolicyRestriction.ValueEquals(other.ResourceControlPolicyRestriction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Condition);
        hash.AddValue(IsPublic);
        hash.AddValue(Principal);
        hash.AddValue(Sources);
        hash.AddValue(ResourceControlPolicyRestriction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
