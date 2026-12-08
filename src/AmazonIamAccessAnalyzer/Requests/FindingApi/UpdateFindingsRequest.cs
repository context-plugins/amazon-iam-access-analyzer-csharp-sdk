using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.FindingApi;

/// <summary>
/// The inputs of the UpdateFindings operation.
/// </summary>
public sealed record UpdateFindingsRequest
{
    public FindingRequestUpdateFindings? Body { get; init; }
}
