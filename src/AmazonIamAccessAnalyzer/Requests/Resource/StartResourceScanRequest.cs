using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Resource;

/// <summary>
/// The inputs of the StartResourceScan operation.
/// </summary>
public sealed record StartResourceScanRequest
{
    public ResourceScanRequest? Body { get; init; }
}
