using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record S3ExpressDirectoryBucketConfiguration
{
    /// <summary>
    /// The proposed bucket policy for the Amazon S3 directory bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketPolicy")]
    public string? BucketPolicy { get; init; }

    /// <summary>
    /// The proposed access points for the Amazon S3 directory bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessPoints")]
    public IReadOnlyDictionary<string, S3ExpressDirectoryAccessPointConfiguration>? AccessPoints
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3ExpressDirectoryBucketConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BucketPolicy.ValueEquals(other.BucketPolicy)
            && AccessPoints.ValueEquals(other.AccessPoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BucketPolicy);
        hash.AddValue(AccessPoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
