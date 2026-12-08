using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the StartPolicyGeneration operation.
/// </summary>
public sealed record StartPolicyGenerationRequest
{
    public PolicyGenerationRequest? Body { get; init; }
}
