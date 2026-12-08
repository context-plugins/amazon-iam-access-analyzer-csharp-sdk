using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Operations;

/// <summary>
/// The inputs of the CreateServiceLinkedAnalyzer operation.
/// </summary>
public sealed record CreateServiceLinkedAnalyzerRequest
{
    public ServiceLinkedAnalyzerRequest? Body { get; init; }
}
