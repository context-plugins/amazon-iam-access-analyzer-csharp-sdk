using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record S3PublicAccessBlockConfiguration
{
    /// <summary>
    /// Specifies whether Amazon S3 should ignore public ACLs for this bucket and objects in this bucket.
    /// </summary>
    [JsonPropertyName("ignorePublicAcls")]
    public required bool IgnorePublicAcls { get; init; }

    /// <summary>
    /// Specifies whether Amazon S3 should restrict public bucket policies for this bucket.
    /// </summary>
    [JsonPropertyName("restrictPublicBuckets")]
    public required bool RestrictPublicBuckets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
