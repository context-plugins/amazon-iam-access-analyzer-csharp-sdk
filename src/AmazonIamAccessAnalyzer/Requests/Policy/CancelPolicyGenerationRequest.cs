namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the CancelPolicyGeneration operation.
/// </summary>
public sealed record CancelPolicyGenerationRequest
{
    /// <summary>
    /// The JobId that is returned by the StartPolicyGeneration operation. The JobId can be used with GetGeneratedPolicy to retrieve the generated policies or used with CancelPolicyGeneration to cancel the policy generation request.
    /// </summary>
    public required string JobId { get; init; }
}
