using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.ArchiveRule;

/// <summary>
/// The inputs of the CreateArchiveRule2 operation.
/// </summary>
public sealed record CreateArchiveRule2Request
{
    /// <summary>
    /// The name of the created analyzer.
    /// </summary>
    public required string AnalyzerName { get; init; }

    public AnalyzerArchiveRuleRequest? Body { get; init; }
}
