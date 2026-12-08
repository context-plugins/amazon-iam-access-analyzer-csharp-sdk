using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record AnalyzedResource
{
    /// <summary>
    /// The ARN of the resource that was analyzed.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the resource that was analyzed.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the finding was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which the resource was analyzed.
    /// </summary>
    [JsonPropertyName("analyzedAt")]
    public required DateTimeOffset AnalyzedAt { get; init; }

    /// <summary>
    /// The time at which the finding was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Indicates whether the policy that generated the finding grants public access to the resource.
    /// </summary>
    [JsonPropertyName("isPublic")]
    public required bool IsPublic { get; init; }

    /// <summary>
    /// The actions that an external principal is granted permission to use by the policy that generated the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<string>? Actions { get; init; }

    /// <summary>
    /// Indicates how the access that generated the finding is granted. This is populated for Amazon S3 bucket findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sharedVia")]
    public IReadOnlyList<string>? SharedVia { get; init; }

    /// <summary>
    /// The current status of the finding generated from the analyzed resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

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
    /// An error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalyzedResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceArn.ValueEquals(other.ResourceArn)
            && ResourceType.ValueEquals(other.ResourceType)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AnalyzedAt.ValueEquals(other.AnalyzedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && IsPublic.ValueEquals(other.IsPublic)
            && Actions.ValueEquals(other.Actions)
            && SharedVia.ValueEquals(other.SharedVia)
            && Status.ValueEquals(other.Status)
            && ResourceOwnerAccount.ValueEquals(other.ResourceOwnerAccount)
            && Error.ValueEquals(other.Error)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceArn);
        hash.AddValue(ResourceType);
        hash.AddValue(CreatedAt);
        hash.AddValue(AnalyzedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(IsPublic);
        hash.AddValue(Actions);
        hash.AddValue(SharedVia);
        hash.AddValue(Status);
        hash.AddValue(ResourceOwnerAccount);
        hash.AddValue(Error);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
