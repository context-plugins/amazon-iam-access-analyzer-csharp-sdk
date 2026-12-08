using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ConfigurationModel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsSnapshot")]
    public EbsSnapshotConfiguration? EbsSnapshot { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrRepository")]
    public EcrRepositoryConfiguration? EcrRepository { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamRole")]
    public IamRoleConfiguration? IamRole { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("efsFileSystem")]
    public EfsFileSystemConfiguration? EfsFileSystem { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKey")]
    public KmsKeyConfiguration? KmsKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rdsDbClusterSnapshot")]
    public RdsDbClusterSnapshotConfiguration? RdsDbClusterSnapshot { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rdsDbSnapshot")]
    public RdsDbSnapshotConfiguration? RdsDbSnapshot { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretsManagerSecret")]
    public SecretsManagerSecretConfiguration? SecretsManagerSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Bucket")]
    public S3BucketConfiguration? S3Bucket { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snsTopic")]
    public SnsTopicConfiguration? SnsTopic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sqsQueue")]
    public SqsQueueConfiguration? SqsQueue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3ExpressDirectoryBucket")]
    public S3ExpressDirectoryBucketConfiguration? S3ExpressDirectoryBucket { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamodbStream")]
    public DynamodbStreamConfiguration? DynamodbStream { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamodbTable")]
    public DynamodbTableConfiguration? DynamodbTable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
