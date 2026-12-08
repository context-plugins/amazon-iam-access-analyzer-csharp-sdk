using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record FindingSummary
{
    /// <summary>
    /// The ID of the finding.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The action in the analyzed policy statement that an external principal has permission to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public IReadOnlyList<string>? Action { get; init; }

    /// <summary>
    /// The resource that the external principal has access to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resource")]
    public string? Resource { get; init; }

    /// <summary>
    /// Indicates whether the finding reports a resource that has a policy that allows public access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPublic")]
    public bool? IsPublic { get; init; }

    /// <summary>
    /// The type of the resource that the external principal has access to.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The condition in the analyzed policy statement that resulted in a finding.
    /// </summary>
    [JsonPropertyName("condition")]
    public required IReadOnlyDictionary<string, string> Condition
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The time at which the finding was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the resource-based policy that generated the finding was analyzed.
    /// </summary>
    [JsonPropertyName("analyzedAt")]
    public required DateTimeOffset AnalyzedAt { get; init; }

    /// <summary>
    /// The time at which the finding was most recently updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The status of the finding.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID that owns the resource.
    /// </summary>
    [JsonPropertyName("resourceOwnerAccount")]
    public required string ResourceOwnerAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error that resulted in an Error finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// The sources of the finding. This indicates how the access that generated the finding is granted. It is populated for Amazon S3 bucket findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<FindingSource>? Sources { get; init; }

    /// <summary>
    /// The type of restriction applied to the finding by the resource owner with an Organizations resource control policy (RCP).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceControlPolicyRestriction")]
    public string? ResourceControlPolicyRestriction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FindingSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Principal.ValueEquals(other.Principal)
            && Action.ValueEquals(other.Action)
            && Resource.ValueEquals(other.Resource)
            && IsPublic.ValueEquals(other.IsPublic)
            && ResourceType.ValueEquals(other.ResourceType)
            && Condition.ValueEquals(other.Condition)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AnalyzedAt.ValueEquals(other.AnalyzedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Status.ValueEquals(other.Status)
            && ResourceOwnerAccount.ValueEquals(other.ResourceOwnerAccount)
            && Error.ValueEquals(other.Error)
            && Sources.ValueEquals(other.Sources)
            && ResourceControlPolicyRestriction.ValueEquals(other.ResourceControlPolicyRestriction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Principal);
        hash.AddValue(Action);
        hash.AddValue(Resource);
        hash.AddValue(IsPublic);
        hash.AddValue(ResourceType);
        hash.AddValue(Condition);
        hash.AddValue(CreatedAt);
        hash.AddValue(AnalyzedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Status);
        hash.AddValue(ResourceOwnerAccount);
        hash.AddValue(Error);
        hash.AddValue(Sources);
        hash.AddValue(ResourceControlPolicyRestriction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
