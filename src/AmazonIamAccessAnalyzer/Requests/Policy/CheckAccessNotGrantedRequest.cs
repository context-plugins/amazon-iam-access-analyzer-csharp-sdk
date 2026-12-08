using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the CheckAccessNotGranted operation.
/// </summary>
public sealed record CheckAccessNotGrantedRequest
{
    public PolicyCheckAccessNotGrantedRequest? Body { get; init; }
}
