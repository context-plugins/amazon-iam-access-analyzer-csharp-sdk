using System;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record PolicyCheckNoNewAccessRequest
{
    /// <summary>
    /// The JSON policy document to use as the content for the updated policy.
    /// </summary>
    [JsonPropertyName("newPolicyDocument")]
    public required string NewPolicyDocument
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON policy document to use as the content for the existing policy.
    /// </summary>
    [JsonPropertyName("existingPolicyDocument")]
    public required string ExistingPolicyDocument
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of policy to compare. Identity policies grant permissions to IAM principals. Identity policies include managed and inline policies for IAM roles, users, and groups. Resource policies grant permissions on Amazon Web Services resources. Resource policies include trust policies for IAM roles and bucket policies for Amazon S3 buckets. You can provide a generic input such as identity policy or resource policy or a specific input such as managed policy or Amazon S3 bucket policy.
    /// </summary>
    [JsonPropertyName("policyType")]
    public required string PolicyType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
