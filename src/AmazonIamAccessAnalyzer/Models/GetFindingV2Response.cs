using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record GetFindingV2Response
{
    /// <summary>
    /// The time at which the resource-based policy or IAM entity that generated the finding was analyzed.
    /// </summary>
    [JsonPropertyName("analyzedAt")]
    public required DateTimeOffset AnalyzedAt { get; init; }

    /// <summary>
    /// The time at which the finding was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// An error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// The ID of the finding to retrieve.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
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

    /// <summary>
    /// The resource that generated the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resource")]
    public string? Resource { get; init; }

    /// <summary>
    /// The type of the resource identified in the finding.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tye Amazon Web Services account ID that owns the resource.
    /// </summary>
    [JsonPropertyName("resourceOwnerAccount")]
    public required string ResourceOwnerAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The time at which the finding was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// A localized message that explains the finding and provides guidance on how to address it.
    /// </summary>
    [JsonPropertyName("findingDetails")]
    public required IReadOnlyList<FindingDetails> FindingDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the finding. For external access analyzers, the type is ExternalAccess. For unused access analyzers, the type can be UnusedIAMRole, UnusedIAMUserAccessKey, UnusedIAMUserPassword, or UnusedPermission. For internal access analyzers, the type is InternalAccess.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingType")]
    public string? FindingType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetFindingV2Response? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalyzedAt.ValueEquals(other.AnalyzedAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Error.ValueEquals(other.Error)
            && Id.ValueEquals(other.Id)
            && NextToken.ValueEquals(other.NextToken)
            && Resource.ValueEquals(other.Resource)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceOwnerAccount.ValueEquals(other.ResourceOwnerAccount)
            && Status.ValueEquals(other.Status)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FindingDetails.ValueEquals(other.FindingDetails)
            && FindingType.ValueEquals(other.FindingType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalyzedAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(Error);
        hash.AddValue(Id);
        hash.AddValue(NextToken);
        hash.AddValue(Resource);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceOwnerAccount);
        hash.AddValue(Status);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FindingDetails);
        hash.AddValue(FindingType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
