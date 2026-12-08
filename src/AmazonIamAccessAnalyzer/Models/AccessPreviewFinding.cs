using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record AccessPreviewFinding
{
    /// <summary>
    /// The ID of the access preview finding. This ID uniquely identifies the element in the list of access preview findings and is not related to the finding ID in Access Analyzer.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The existing ID of the finding in IAM Access Analyzer, provided only for existing findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("existingFindingId")]
    public string? ExistingFindingId { get; init; }

    /// <summary>
    /// The existing status of the finding, provided only for existing findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("existingFindingStatus")]
    public string? ExistingFindingStatus { get; init; }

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
    /// The action in the analyzed policy statement that an external principal has permission to perform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public IReadOnlyList<string>? Action { get; init; }

    /// <summary>
    /// The condition in the analyzed policy statement that resulted in a finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition")]
    public IReadOnlyDictionary<string, string>? Condition
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The resource that an external principal has access to. This is the resource associated with the access preview.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resource")]
    public string? Resource { get; init; }

    /// <summary>
    /// Indicates whether the policy that generated the finding allows public access to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPublic")]
    public bool? IsPublic { get; init; }

    /// <summary>
    /// The type of the resource that can be accessed in the finding.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the access preview finding was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Provides context on how the access preview finding compares to existing access identified in IAM Access Analyzer. New - The finding is for newly-introduced access. Unchanged - The preview finding is an existing finding that would remain unchanged. Changed - The preview finding is an existing finding with a change in status. For example, a Changed finding with preview status Resolved and existing status Active indicates the existing Active finding would become Resolved as a result of the proposed permissions change.
    /// </summary>
    [JsonPropertyName("changeType")]
    public required string ChangeType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The preview status of the finding. This is what the status of the finding would be after permissions deployment. For example, a Changed finding with preview status Resolved and existing status Active indicates the existing Active finding would become Resolved as a result of the proposed permissions change.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID that owns the resource. For most Amazon Web Services resources, the owning account is the account in which the resource was created.
    /// </summary>
    [JsonPropertyName("resourceOwnerAccount")]
    public required string ResourceOwnerAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An error.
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

    public virtual bool Equals(AccessPreviewFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ExistingFindingId.ValueEquals(other.ExistingFindingId)
            && ExistingFindingStatus.ValueEquals(other.ExistingFindingStatus)
            && Principal.ValueEquals(other.Principal)
            && Action.ValueEquals(other.Action)
            && Condition.ValueEquals(other.Condition)
            && Resource.ValueEquals(other.Resource)
            && IsPublic.ValueEquals(other.IsPublic)
            && ResourceType.ValueEquals(other.ResourceType)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ChangeType.ValueEquals(other.ChangeType)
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
        hash.AddValue(ExistingFindingId);
        hash.AddValue(ExistingFindingStatus);
        hash.AddValue(Principal);
        hash.AddValue(Action);
        hash.AddValue(Condition);
        hash.AddValue(Resource);
        hash.AddValue(IsPublic);
        hash.AddValue(ResourceType);
        hash.AddValue(CreatedAt);
        hash.AddValue(ChangeType);
        hash.AddValue(Status);
        hash.AddValue(ResourceOwnerAccount);
        hash.AddValue(Error);
        hash.AddValue(Sources);
        hash.AddValue(ResourceControlPolicyRestriction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
