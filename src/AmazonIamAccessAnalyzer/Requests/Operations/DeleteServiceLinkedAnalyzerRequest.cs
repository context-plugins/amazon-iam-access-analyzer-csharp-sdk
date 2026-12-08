namespace AmazonIamAccessAnalyzer.Requests.Operations;

/// <summary>
/// The inputs of the DeleteServiceLinkedAnalyzer operation.
/// </summary>
public sealed record DeleteServiceLinkedAnalyzerRequest
{
    /// <summary>
    /// The name of the service-linked analyzer to delete. Service-linked analyzer names follow the format _AccessAnalyzerFor{ServiceName}-{Id}.
    /// </summary>
    public required string AnalyzerName { get; init; }

    /// <summary>
    /// A client token.
    /// </summary>
    public string? ClientToken { get; init; }
}
