namespace AmazonIamAccessAnalyzer.Requests.FindingApi;

/// <summary>
/// The inputs of the GetFinding operation.
/// </summary>
public sealed record GetFindingRequest
{
    /// <summary>
    /// The ID of the finding to retrieve.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The ARN of the analyzer that generated the finding.
    /// </summary>
    public required string AnalyzerArn { get; init; }
}
