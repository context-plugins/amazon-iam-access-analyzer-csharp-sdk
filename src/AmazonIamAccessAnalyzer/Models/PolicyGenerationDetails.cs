using System;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record PolicyGenerationDetails
{
    /// <summary>
    /// The ARN of the IAM entity (user or role) for which you are generating a policy.
    /// </summary>
    [JsonPropertyName("principalArn")]
    public required string PrincipalArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
