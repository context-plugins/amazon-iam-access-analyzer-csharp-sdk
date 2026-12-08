using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.AnalyzedResourceApi;

/// <summary>
/// The inputs of the ListAnalyzedResources operation.
/// </summary>
public sealed record ListAnalyzedResourcesRequest
{
    public AnalyzedResourceRequest? Body { get; init; }
}
