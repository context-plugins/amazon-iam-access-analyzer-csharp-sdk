using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record FindingDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internalAccessDetails")]
    public InternalAccessDetails? InternalAccessDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalAccessDetails")]
    public ExternalAccessDetails? ExternalAccessDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unusedPermissionDetails")]
    public UnusedPermissionDetails? UnusedPermissionDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unusedIamUserAccessKeyDetails")]
    public UnusedIamUserAccessKeyDetails? UnusedIamUserAccessKeyDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unusedIamRoleDetails")]
    public UnusedIamRoleDetails? UnusedIamRoleDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unusedIamUserPasswordDetails")]
    public UnusedIamUserPasswordDetails? UnusedIamUserPasswordDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
