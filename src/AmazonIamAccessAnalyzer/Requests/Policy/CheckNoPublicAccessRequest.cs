using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the CheckNoPublicAccess operation.
/// </summary>
public sealed record CheckNoPublicAccessRequest
{
    public PolicyCheckNoPublicAccessRequest? Body { get; init; }
}
