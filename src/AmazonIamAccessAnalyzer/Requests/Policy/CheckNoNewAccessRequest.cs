using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the CheckNoNewAccess operation.
/// </summary>
public sealed record CheckNoNewAccessRequest
{
    public PolicyCheckNoNewAccessRequest? Body { get; init; }
}
