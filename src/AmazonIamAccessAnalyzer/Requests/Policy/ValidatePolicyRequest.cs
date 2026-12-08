using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the ValidatePolicy operation.
/// </summary>
public sealed record ValidatePolicyRequest
{
    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    public string? NextToken { get; init; }

    public PolicyValidationRequest? Body { get; init; }
}
