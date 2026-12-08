using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.FindingApi;

/// <summary>
/// The inputs of the ListFindings operation.
/// </summary>
public sealed record ListFindingsRequest
{
    public FindingRequest? Body { get; init; }
}
