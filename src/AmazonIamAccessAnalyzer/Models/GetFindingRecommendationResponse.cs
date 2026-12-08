using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record GetFindingRecommendationResponse
{
    /// <summary>
    /// The time at which the retrieval of the finding recommendation was started.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required DateTimeOffset StartedAt { get; init; }

    /// <summary>
    /// The time at which the retrieval of the finding recommendation was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// A token used for pagination of results returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public RecommendationError? Error { get; init; }

    /// <summary>
    /// The ARN of the resource of the finding.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A group of recommended steps for the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedSteps")]
    public IReadOnlyList<RecommendedStep>? RecommendedSteps { get; init; }

    /// <summary>
    /// The type of recommendation for the finding.
    /// </summary>
    [JsonPropertyName("recommendationType")]
    public required string RecommendationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the retrieval of the finding recommendation.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetFindingRecommendationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartedAt.ValueEquals(other.StartedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && NextToken.ValueEquals(other.NextToken)
            && Error.ValueEquals(other.Error)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && RecommendedSteps.ValueEquals(other.RecommendedSteps)
            && RecommendationType.ValueEquals(other.RecommendationType)
            && Status.ValueEquals(other.Status)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(NextToken);
        hash.AddValue(Error);
        hash.AddValue(ResourceArn);
        hash.AddValue(RecommendedSteps);
        hash.AddValue(RecommendationType);
        hash.AddValue(Status);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
