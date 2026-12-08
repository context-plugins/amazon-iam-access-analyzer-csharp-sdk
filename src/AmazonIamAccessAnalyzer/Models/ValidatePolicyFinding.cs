using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record ValidatePolicyFinding
{
    /// <summary>
    /// A localized message that explains the finding and provides guidance on how to address it.
    /// </summary>
    [JsonPropertyName("findingDetails")]
    public required string FindingDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The impact of the finding. Security warnings report when the policy allows access that we consider overly permissive. Errors report when a part of the policy is not functional. Warnings report non-security issues when a policy does not conform to policy writing best practices. Suggestions recommend stylistic improvements in the policy that do not impact access.
    /// </summary>
    [JsonPropertyName("findingType")]
    public required string FindingType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The issue code provides an identifier of the issue associated with this finding.
    /// </summary>
    [JsonPropertyName("issueCode")]
    public required string IssueCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A link to additional documentation about the type of finding.
    /// </summary>
    [JsonPropertyName("learnMoreLink")]
    public required string LearnMoreLink
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of locations in the policy document that are related to the finding. The issue code provides a summary of an issue identified by the finding.
    /// </summary>
    [JsonPropertyName("locations")]
    public required IReadOnlyList<Location> Locations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidatePolicyFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingDetails.ValueEquals(other.FindingDetails)
            && FindingType.ValueEquals(other.FindingType)
            && IssueCode.ValueEquals(other.IssueCode)
            && LearnMoreLink.ValueEquals(other.LearnMoreLink)
            && Locations.ValueEquals(other.Locations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingDetails);
        hash.AddValue(FindingType);
        hash.AddValue(IssueCode);
        hash.AddValue(LearnMoreLink);
        hash.AddValue(Locations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
