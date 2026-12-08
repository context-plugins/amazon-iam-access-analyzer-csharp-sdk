namespace AmazonIamAccessAnalyzer.Requests.Operations;

/// <summary>
/// The inputs of the GetFindingRecommendation operation.
/// </summary>
public sealed record GetFindingRecommendationRequest
{
    /// <summary>
    /// The unique ID for the finding recommendation.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The ARN of the analyzer used to generate the finding recommendation.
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
