namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the GetGeneratedPolicy operation.
/// </summary>
public sealed record GetGeneratedPolicyRequest
{
    /// <summary>
    /// The JobId that is returned by the StartPolicyGeneration operation. The JobId can be used with GetGeneratedPolicy to retrieve the generated policies or used with CancelPolicyGeneration to cancel the policy generation request.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The level of detail that you want to generate. You can specify whether to generate policies with placeholders for resource ARNs for actions that support resource level granularity in policies. For example, in the resource section of a policy, you can receive a placeholder such as "Resource":"arn:aws:s3:::${BucketName}" instead of "*".
    /// </summary>
    public bool? IncludeResourcePlaceholders { get; init; }

    /// <summary>
    /// The level of detail that you want to generate. You can specify whether to generate service-level policies. IAM Access Analyzer uses iam:servicelastaccessed to identify services that have been used recently to create this service-level template.
    /// </summary>
    public bool? IncludeServiceLevelTemplate { get; init; }
}
