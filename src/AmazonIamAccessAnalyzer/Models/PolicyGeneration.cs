using System;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record PolicyGeneration
{
    /// <summary>
    /// The JobId that is returned by the StartPolicyGeneration operation. The JobId can be used with GetGeneratedPolicy to retrieve the generated policies or used with CancelPolicyGeneration to cancel the policy generation request.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM entity (user or role) for which you are generating a policy.
    /// </summary>
    [JsonPropertyName("principalArn")]
    public required string PrincipalArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the policy generation request.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A timestamp of when the policy generation started.
    /// </summary>
    [JsonPropertyName("startedOn")]
    public required DateTimeOffset StartedOn { get; init; }

    /// <summary>
    /// A timestamp of when the policy generation was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedOn")]
    public DateTimeOffset? CompletedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
