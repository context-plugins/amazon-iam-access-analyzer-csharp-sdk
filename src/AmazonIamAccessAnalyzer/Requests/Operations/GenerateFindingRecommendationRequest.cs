namespace AmazonIamAccessAnalyzer.Requests.Operations;

/// <summary>
/// The inputs of the GenerateFindingRecommendation operation.
/// </summary>
public sealed record GenerateFindingRecommendationRequest
{
    /// <summary>
    /// The unique ID for the finding recommendation.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The ARN of the analyzer used to generate the finding recommendation.
    /// </summary>
    public required string AnalyzerArn { get; init; }
}
