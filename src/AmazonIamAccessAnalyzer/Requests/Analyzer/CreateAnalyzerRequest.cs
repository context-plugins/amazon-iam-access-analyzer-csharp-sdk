using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the CreateAnalyzer operation.
/// </summary>
public sealed record CreateAnalyzerRequest
{
    public AnalyzerRequest? Body { get; init; }
}
