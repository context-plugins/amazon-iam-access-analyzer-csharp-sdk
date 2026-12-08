using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record S3BucketConfiguration
{
    /// <summary>
    /// The proposed bucket policy for the Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketPolicy")]
    public string? BucketPolicy { get; init; }

    /// <summary>
    /// The proposed list of ACL grants for the Amazon S3 bucket. You can propose up to 100 ACL grants per bucket. If the proposed grant configuration is for an existing bucket, the access preview uses the proposed list of grant configurations in place of the existing grants. Otherwise, the access preview uses the existing grants for the bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketAclGrants")]
    public IReadOnlyList<S3BucketAclGrantConfiguration>? BucketAclGrants { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketPublicAccessBlock")]
    public S3PublicAccessBlockConfiguration? BucketPublicAccessBlock { get; init; }

    /// <summary>
    /// The configuration of Amazon S3 access points or multi-region access points for the bucket. You can propose up to 10 new access points per bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPoints")]
    public IReadOnlyDictionary<string, S3AccessPointConfiguration>? AccessPoints
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3BucketConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BucketPolicy.ValueEquals(other.BucketPolicy)
            && BucketAclGrants.ValueEquals(other.BucketAclGrants)
            && BucketPublicAccessBlock.ValueEquals(other.BucketPublicAccessBlock)
            && AccessPoints.ValueEquals(other.AccessPoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BucketPolicy);
        hash.AddValue(BucketAclGrants);
        hash.AddValue(BucketPublicAccessBlock);
        hash.AddValue(AccessPoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
