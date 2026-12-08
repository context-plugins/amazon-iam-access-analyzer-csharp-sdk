namespace AmazonIamAccessAnalyzer.Requests.AnalyzedResourceApi;

/// <summary>
/// The inputs of the GetAnalyzedResource operation.
/// </summary>
public sealed record GetAnalyzedResourceRequest
{
    /// <summary>
    /// The ARN of the analyzer to retrieve information from.
    /// </summary>
    public required string AnalyzerArn { get; init; }

    /// <summary>
    /// The ARN of the resource to retrieve information about.
    /// </summary>
    public required string ResourceArn { get; init; }
}
