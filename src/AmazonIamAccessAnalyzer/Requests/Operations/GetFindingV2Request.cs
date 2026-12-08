namespace AmazonIamAccessAnalyzer.Requests.Operations;

/// <summary>
/// The inputs of the GetFindingV2 operation.
/// </summary>
public sealed record GetFindingV2Request
{
    /// <summary>
    /// The ID of the finding to retrieve.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The ARN of the analyzer that generated the finding.
    /// </summary>
    public required string AnalyzerArn { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    public string? NextToken { get; init; }
}
