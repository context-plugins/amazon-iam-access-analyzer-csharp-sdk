using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Analyzer;

/// <summary>
/// The inputs of the GetFindingsStatistics operation.
/// </summary>
public sealed record GetFindingsStatisticsRequest
{
    public AnalyzerFindingsStatisticsRequest? Body { get; init; }
}
