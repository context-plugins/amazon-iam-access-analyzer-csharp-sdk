using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.ArchiveRule;

/// <summary>
/// The inputs of the ApplyArchiveRule operation.
/// </summary>
public sealed record ApplyArchiveRuleRequest
{
    public ArchiveRuleRequest? Body { get; init; }
}
