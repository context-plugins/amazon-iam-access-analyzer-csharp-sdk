using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.AccessPreviewApi;

/// <summary>
/// The inputs of the CreateAccessPreview operation.
/// </summary>
public sealed record CreateAccessPreviewRequest
{
    public AccessPreviewRequest? Body { get; init; }
}
