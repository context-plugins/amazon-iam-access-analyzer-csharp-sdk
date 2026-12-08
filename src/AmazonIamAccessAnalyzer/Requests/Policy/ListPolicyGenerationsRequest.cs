namespace AmazonIamAccessAnalyzer.Requests.Policy;

/// <summary>
/// The inputs of the ListPolicyGenerations operation.
/// </summary>
public sealed record ListPolicyGenerationsRequest
{
    /// <summary>
    /// The ARN of the IAM entity (user or role) for which you are generating a policy. Use this with ListGeneratedPolicies to filter the results to only include results for a specific principal.
    /// </summary>
    public string? PrincipalArn { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    public string? NextToken { get; init; }
}
