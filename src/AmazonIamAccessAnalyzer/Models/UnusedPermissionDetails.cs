using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIamAccessAnalyzer.Core.Extensions;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer.Models;

public record UnusedPermissionDetails
{
    /// <summary>
    /// A list of unused actions for which the unused access finding was generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<UnusedAction>? Actions { get; init; }

    /// <summary>
    /// The namespace of the Amazon Web Services service that contains the unused actions.
    /// </summary>
    [JsonPropertyName("serviceNamespace")]
    public required string ServiceNamespace
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the permission was last accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastAccessed")]
    public DateTimeOffset? LastAccessed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UnusedPermissionDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Actions.ValueEquals(other.Actions)
            && ServiceNamespace.ValueEquals(other.ServiceNamespace)
            && LastAccessed.ValueEquals(other.LastAccessed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Actions);
        hash.AddValue(ServiceNamespace);
        hash.AddValue(LastAccessed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
