using System;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record UnusedPermissionsRecommendedStep
{
    /// <summary>
    /// The time at which the existing policy for the unused permissions finding was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyUpdatedAt")]
    public DateTimeOffset? PolicyUpdatedAt { get; init; }

    /// <summary>
    /// A recommendation of whether to create or detach a policy for an unused permissions finding.
    /// </summary>
    [JsonPropertyName("recommendedAction")]
    public required string RecommendedAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If the recommended action for the unused permissions finding is to replace the existing policy, the contents of the recommended policy to replace the policy specified in the existingPolicyId field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedPolicy")]
    public string? RecommendedPolicy { get; init; }

    /// <summary>
    /// If the recommended action for the unused permissions finding is to detach a policy, the ID of an existing policy to be detached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("existingPolicyId")]
    public string? ExistingPolicyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
