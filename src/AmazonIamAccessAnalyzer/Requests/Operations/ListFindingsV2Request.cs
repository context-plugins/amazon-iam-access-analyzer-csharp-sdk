using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Operations;

/// <summary>
/// The inputs of the ListFindingsV2 operation.
/// </summary>
public sealed record ListFindingsV2Request
{
    public Findingv2Request? Body { get; init; }
}
