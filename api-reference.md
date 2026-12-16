# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIamAccessAnalyzerClient](src/AmazonIamAccessAnalyzer/AmazonIamAccessAnalyzerClient.cs)

## AccessPreviewApi

> Source: [AccessPreviewApi](src/AmazonIamAccessAnalyzer/Api/AccessPreviewApi.cs)

<details>
<summary><code>Task&lt;CreateAccessPreviewResponse&gt; CreateAccessPreview(CreateAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an access preview that allows you to preview IAM Access Analyzer findings for your resource before deploying resource permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPreviewApi.CreateAccessPreview(new CreateAccessPreviewRequest());
    // TODO: Handle 'response' of type CreateAccessPreviewResponse
}
catch (ApiException<CreateAccessPreviewError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPreviewApi.CreateAccessPreviewAsResult(new CreateAccessPreviewRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAccessPreviewResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessPreviewRequest](src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/CreateAccessPreviewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAccessPreviewResponse](src/AmazonIamAccessAnalyzer/Models/CreateAccessPreviewResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CreateAccessPreviewError](src/AmazonIamAccessAnalyzer/Errors/CreateAccessPreviewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAccessPreviewResponse, CreateAccessPreviewError&gt;&gt; CreateAccessPreviewAsResult(CreateAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAccessPreviewResponse&gt; GetAccessPreview(GetAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an access preview for the specified analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPreviewApi.GetAccessPreview(new GetAccessPreviewRequest
    {
        AccessPreviewId = "some example string",
        AnalyzerArn = "some example string",
    });
    // TODO: Handle 'response' of type GetAccessPreviewResponse
}
catch (ApiException<GetAccessPreviewError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPreviewApi.GetAccessPreviewAsResult(new GetAccessPreviewRequest
{
    AccessPreviewId = "some example string",
    AnalyzerArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAccessPreviewResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPreviewRequest](src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/GetAccessPreviewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAccessPreviewResponse](src/AmazonIamAccessAnalyzer/Models/GetAccessPreviewResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetAccessPreviewError](src/AmazonIamAccessAnalyzer/Errors/GetAccessPreviewError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAccessPreviewResponse, GetAccessPreviewError&gt;&gt; GetAccessPreviewAsResult(GetAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccessPreviewFindingsResponse&gt; ListAccessPreviewFindings(ListAccessPreviewFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of access preview findings generated by the specified access preview.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPreviewApi.ListAccessPreviewFindings(new ListAccessPreviewFindingsRequest
    {
        AccessPreviewId = "some example string",
    });
    // TODO: Handle 'response' of type ListAccessPreviewFindingsResponse
}
catch (ApiException<ListAccessPreviewFindingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPreviewApi.ListAccessPreviewFindingsAsResult(new ListAccessPreviewFindingsRequest
{
    AccessPreviewId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAccessPreviewFindingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessPreviewFindingsRequest](src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/ListAccessPreviewFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccessPreviewFindingsResponse](src/AmazonIamAccessAnalyzer/Models/ListAccessPreviewFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListAccessPreviewFindingsError](src/AmazonIamAccessAnalyzer/Errors/ListAccessPreviewFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAccessPreviewFindingsResponse, ListAccessPreviewFindingsError&gt;&gt; ListAccessPreviewFindingsAsResult(ListAccessPreviewFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccessPreviewsResponse&gt; ListAccessPreviews(ListAccessPreviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of access previews for the specified analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPreviewApi.ListAccessPreviews(new ListAccessPreviewsRequest
    {
        AnalyzerArn = "some example string",
    });
    // TODO: Handle 'response' of type ListAccessPreviewsResponse
}
catch (ApiException<ListAccessPreviewsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPreviewApi.ListAccessPreviewsAsResult(new ListAccessPreviewsRequest
{
    AnalyzerArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAccessPreviewsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessPreviewsRequest](src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/ListAccessPreviewsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccessPreviewsResponse](src/AmazonIamAccessAnalyzer/Models/ListAccessPreviewsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListAccessPreviewsError](src/AmazonIamAccessAnalyzer/Errors/ListAccessPreviewsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAccessPreviewsResponse, ListAccessPreviewsError&gt;&gt; ListAccessPreviewsAsResult(ListAccessPreviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AnalyzedResourceApi

> Source: [AnalyzedResourceApi](src/AmazonIamAccessAnalyzer/Api/AnalyzedResourceApi.cs)

<details>
<summary><code>Task&lt;GetAnalyzedResourceResponse&gt; GetAnalyzedResource(GetAnalyzedResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a resource that was analyzed. This action is supported only for external access analyzers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalyzedResourceApi.GetAnalyzedResource(new GetAnalyzedResourceRequest
    {
        AnalyzerArn = "some example string",
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GetAnalyzedResourceResponse
}
catch (ApiException<GetAnalyzedResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnalyzedResourceApi.GetAnalyzedResourceAsResult(new GetAnalyzedResourceRequest
{
    AnalyzerArn = "some example string",
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAnalyzedResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnalyzedResourceRequest](src/AmazonIamAccessAnalyzer/Requests/AnalyzedResourceApi/GetAnalyzedResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnalyzedResourceResponse](src/AmazonIamAccessAnalyzer/Models/GetAnalyzedResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetAnalyzedResourceError](src/AmazonIamAccessAnalyzer/Errors/GetAnalyzedResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAnalyzedResourceResponse, GetAnalyzedResourceError&gt;&gt; GetAnalyzedResourceAsResult(GetAnalyzedResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnalyzedResourcesResponse&gt; ListAnalyzedResources(ListAnalyzedResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of resources of the specified type that have been analyzed by the specified analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnalyzedResourceApi.ListAnalyzedResources(new ListAnalyzedResourcesRequest());
    // TODO: Handle 'response' of type ListAnalyzedResourcesResponse
}
catch (ApiException<ListAnalyzedResourcesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnalyzedResourceApi.ListAnalyzedResourcesAsResult(new ListAnalyzedResourcesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAnalyzedResourcesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnalyzedResourcesRequest](src/AmazonIamAccessAnalyzer/Requests/AnalyzedResourceApi/ListAnalyzedResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnalyzedResourcesResponse](src/AmazonIamAccessAnalyzer/Models/ListAnalyzedResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListAnalyzedResourcesError](src/AmazonIamAccessAnalyzer/Errors/ListAnalyzedResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAnalyzedResourcesResponse, ListAnalyzedResourcesError&gt;&gt; ListAnalyzedResourcesAsResult(ListAnalyzedResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Analyzer

> Source: [Analyzer](src/AmazonIamAccessAnalyzer/Api/Analyzer.cs)

<details>
<summary><code>Task&lt;CreateAnalyzerResponse&gt; CreateAnalyzer(CreateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an analyzer for your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.CreateAnalyzer(new CreateAnalyzerRequest());
    // TODO: Handle 'response' of type CreateAnalyzerResponse
}
catch (ApiException<CreateAnalyzerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.CreateAnalyzerAsResult(new CreateAnalyzerRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAnalyzerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnalyzerRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/CreateAnalyzerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAnalyzerResponse](src/AmazonIamAccessAnalyzer/Models/CreateAnalyzerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CreateAnalyzerError](src/AmazonIamAccessAnalyzer/Errors/CreateAnalyzerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAnalyzerResponse, CreateAnalyzerError&gt;&gt; CreateAnalyzerAsResult(CreateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; CreateArchiveRule(CreateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an archive rule for the specified analyzer. Archive rules automatically archive new findings that meet the criteria you define when you create the rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.CreateArchiveRule(new CreateArchiveRuleRequest
    {
        AnalyzerName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CreateArchiveRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.CreateArchiveRuleAsResult(new CreateArchiveRuleRequest
{
    AnalyzerName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateArchiveRuleRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/CreateArchiveRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CreateArchiveRuleError](src/AmazonIamAccessAnalyzer/Errors/CreateArchiveRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, CreateArchiveRuleError&gt;&gt; CreateArchiveRuleAsResult(CreateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteAnalyzer(DeleteAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified analyzer. When you delete an analyzer, IAM Access Analyzer is disabled for the account or organization in the current or specific Region. All findings that were generated by the analyzer are deleted. You cannot undo this action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.DeleteAnalyzer(new DeleteAnalyzerRequest
    {
        AnalyzerName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteAnalyzerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.DeleteAnalyzerAsResult(new DeleteAnalyzerRequest
{
    AnalyzerName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnalyzerRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/DeleteAnalyzerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[DeleteAnalyzerError](src/AmazonIamAccessAnalyzer/Errors/DeleteAnalyzerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteAnalyzerError&gt;&gt; DeleteAnalyzerAsResult(DeleteAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteArchiveRule(DeleteArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified archive rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.DeleteArchiveRule(new DeleteArchiveRuleRequest
    {
        AnalyzerName = "some example string",
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteArchiveRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.DeleteArchiveRuleAsResult(new DeleteArchiveRuleRequest
{
    AnalyzerName = "some example string",
    RuleName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteArchiveRuleRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/DeleteArchiveRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[DeleteArchiveRuleError](src/AmazonIamAccessAnalyzer/Errors/DeleteArchiveRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteArchiveRuleError&gt;&gt; DeleteArchiveRuleAsResult(DeleteArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAnalyzerResponse&gt; GetAnalyzer(GetAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.GetAnalyzer(new GetAnalyzerRequest { AnalyzerName = "some example string" });
    // TODO: Handle 'response' of type GetAnalyzerResponse
}
catch (ApiException<GetAnalyzerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.GetAnalyzerAsResult(new GetAnalyzerRequest { AnalyzerName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAnalyzerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnalyzerRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/GetAnalyzerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnalyzerResponse](src/AmazonIamAccessAnalyzer/Models/GetAnalyzerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetAnalyzerError](src/AmazonIamAccessAnalyzer/Errors/GetAnalyzerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAnalyzerResponse, GetAnalyzerError&gt;&gt; GetAnalyzerAsResult(GetAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetArchiveRuleResponse&gt; GetArchiveRule(GetArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an archive rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.GetArchiveRule(new GetArchiveRuleRequest
    {
        AnalyzerName = "some example string",
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type GetArchiveRuleResponse
}
catch (ApiException<GetArchiveRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.GetArchiveRuleAsResult(new GetArchiveRuleRequest
{
    AnalyzerName = "some example string",
    RuleName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetArchiveRuleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetArchiveRuleRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/GetArchiveRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetArchiveRuleResponse](src/AmazonIamAccessAnalyzer/Models/GetArchiveRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetArchiveRuleError](src/AmazonIamAccessAnalyzer/Errors/GetArchiveRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetArchiveRuleResponse, GetArchiveRuleError&gt;&gt; GetArchiveRuleAsResult(GetArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingsStatisticsResponse&gt; GetFindingsStatistics(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of aggregated finding statistics for an external access or unused access analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.GetFindingsStatistics(new GetFindingsStatisticsRequest());
    // TODO: Handle 'response' of type GetFindingsStatisticsResponse
}
catch (ApiException<GetFindingsStatisticsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.GetFindingsStatisticsAsResult(new GetFindingsStatisticsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingsStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingsStatisticsRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/GetFindingsStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsStatisticsResponse](src/AmazonIamAccessAnalyzer/Models/GetFindingsStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetFindingsStatisticsError](src/AmazonIamAccessAnalyzer/Errors/GetFindingsStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingsStatisticsResponse, GetFindingsStatisticsError&gt;&gt; GetFindingsStatisticsAsResult(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnalyzersResponse&gt; ListAnalyzers(ListAnalyzersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of analyzers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.ListAnalyzers(new ListAnalyzersRequest());
    // TODO: Handle 'response' of type ListAnalyzersResponse
}
catch (ApiException<ListAnalyzersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.ListAnalyzersAsResult(new ListAnalyzersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAnalyzersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnalyzersRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/ListAnalyzersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnalyzersResponse](src/AmazonIamAccessAnalyzer/Models/ListAnalyzersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListAnalyzersError](src/AmazonIamAccessAnalyzer/Errors/ListAnalyzersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAnalyzersResponse, ListAnalyzersError&gt;&gt; ListAnalyzersAsResult(ListAnalyzersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListArchiveRulesResponse&gt; ListArchiveRules(ListArchiveRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of archive rules created for the specified analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.ListArchiveRules(new ListArchiveRulesRequest
    {
        AnalyzerName = "some example string",
    });
    // TODO: Handle 'response' of type ListArchiveRulesResponse
}
catch (ApiException<ListArchiveRulesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.ListArchiveRulesAsResult(new ListArchiveRulesRequest
{
    AnalyzerName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListArchiveRulesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListArchiveRulesRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/ListArchiveRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListArchiveRulesResponse](src/AmazonIamAccessAnalyzer/Models/ListArchiveRulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListArchiveRulesError](src/AmazonIamAccessAnalyzer/Errors/ListArchiveRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListArchiveRulesResponse, ListArchiveRulesError&gt;&gt; ListArchiveRulesAsResult(ListArchiveRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAnalyzerResponse&gt; UpdateAnalyzer(UpdateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the configuration of an existing analyzer. This action is not supported for external access analyzers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.UpdateAnalyzer(new UpdateAnalyzerRequest
    {
        AnalyzerName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAnalyzerResponse
}
catch (ApiException<UpdateAnalyzerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.UpdateAnalyzerAsResult(new UpdateAnalyzerRequest
{
    AnalyzerName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAnalyzerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnalyzerRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/UpdateAnalyzerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAnalyzerResponse](src/AmazonIamAccessAnalyzer/Models/UpdateAnalyzerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[UpdateAnalyzerError](src/AmazonIamAccessAnalyzer/Errors/UpdateAnalyzerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAnalyzerResponse, UpdateAnalyzerError&gt;&gt; UpdateAnalyzerAsResult(UpdateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateArchiveRule(UpdateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the criteria and values for the specified archive rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analyzer.UpdateArchiveRule(new UpdateArchiveRuleRequest
    {
        AnalyzerName = "some example string",
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateArchiveRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Analyzer.UpdateArchiveRuleAsResult(new UpdateArchiveRuleRequest
{
    AnalyzerName = "some example string",
    RuleName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateArchiveRuleRequest](src/AmazonIamAccessAnalyzer/Requests/Analyzer/UpdateArchiveRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[UpdateArchiveRuleError](src/AmazonIamAccessAnalyzer/Errors/UpdateArchiveRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateArchiveRuleError&gt;&gt; UpdateArchiveRuleAsResult(UpdateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ArchiveRule

> Source: [ArchiveRule](src/AmazonIamAccessAnalyzer/Api/ArchiveRule.cs)

<details>
<summary><code>Task&lt;string&gt; ApplyArchiveRule(ApplyArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retroactively applies the archive rule to existing findings that meet the archive rule criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArchiveRule.ApplyArchiveRule(new ApplyArchiveRuleRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<ApplyArchiveRuleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ArchiveRule.ApplyArchiveRuleAsResult(new ApplyArchiveRuleRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApplyArchiveRuleRequest](src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/ApplyArchiveRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ApplyArchiveRuleError](src/AmazonIamAccessAnalyzer/Errors/ApplyArchiveRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, ApplyArchiveRuleError&gt;&gt; ApplyArchiveRuleAsResult(ApplyArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; CreateArchiveRule2(CreateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an archive rule for the specified analyzer. Archive rules automatically archive new findings that meet the criteria you define when you create the rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArchiveRule.CreateArchiveRule2(new CreateArchiveRule2Request
    {
        AnalyzerName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CreateArchiveRule2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ArchiveRule.CreateArchiveRule2AsResult(new CreateArchiveRule2Request
{
    AnalyzerName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateArchiveRule2Request](src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/CreateArchiveRule2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CreateArchiveRule2Error](src/AmazonIamAccessAnalyzer/Errors/CreateArchiveRule2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, CreateArchiveRule2Error&gt;&gt; CreateArchiveRule2AsResult(CreateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteArchiveRule2(DeleteArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified archive rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArchiveRule.DeleteArchiveRule2(new DeleteArchiveRule2Request
    {
        AnalyzerName = "some example string",
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteArchiveRule2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ArchiveRule.DeleteArchiveRule2AsResult(new DeleteArchiveRule2Request
{
    AnalyzerName = "some example string",
    RuleName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteArchiveRule2Request](src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/DeleteArchiveRule2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[DeleteArchiveRule2Error](src/AmazonIamAccessAnalyzer/Errors/DeleteArchiveRule2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteArchiveRule2Error&gt;&gt; DeleteArchiveRule2AsResult(DeleteArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetArchiveRuleResponse&gt; GetArchiveRule2(GetArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an archive rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArchiveRule.GetArchiveRule2(new GetArchiveRule2Request
    {
        AnalyzerName = "some example string",
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type GetArchiveRuleResponse
}
catch (ApiException<GetArchiveRule2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ArchiveRule.GetArchiveRule2AsResult(new GetArchiveRule2Request
{
    AnalyzerName = "some example string",
    RuleName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetArchiveRuleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetArchiveRule2Request](src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/GetArchiveRule2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetArchiveRuleResponse](src/AmazonIamAccessAnalyzer/Models/GetArchiveRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetArchiveRule2Error](src/AmazonIamAccessAnalyzer/Errors/GetArchiveRule2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetArchiveRuleResponse, GetArchiveRule2Error&gt;&gt; GetArchiveRule2AsResult(GetArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListArchiveRulesResponse&gt; ListArchiveRules2(ListArchiveRules2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of archive rules created for the specified analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArchiveRule.ListArchiveRules2(new ListArchiveRules2Request
    {
        AnalyzerName = "some example string",
    });
    // TODO: Handle 'response' of type ListArchiveRulesResponse
}
catch (ApiException<ListArchiveRules2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ArchiveRule.ListArchiveRules2AsResult(new ListArchiveRules2Request
{
    AnalyzerName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListArchiveRulesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListArchiveRules2Request](src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/ListArchiveRules2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListArchiveRulesResponse](src/AmazonIamAccessAnalyzer/Models/ListArchiveRulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListArchiveRules2Error](src/AmazonIamAccessAnalyzer/Errors/ListArchiveRules2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListArchiveRulesResponse, ListArchiveRules2Error&gt;&gt; ListArchiveRules2AsResult(ListArchiveRules2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateArchiveRule2(UpdateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the criteria and values for the specified archive rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArchiveRule.UpdateArchiveRule2(new UpdateArchiveRule2Request
    {
        AnalyzerName = "some example string",
        RuleName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateArchiveRule2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ArchiveRule.UpdateArchiveRule2AsResult(new UpdateArchiveRule2Request
{
    AnalyzerName = "some example string",
    RuleName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateArchiveRule2Request](src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/UpdateArchiveRule2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[UpdateArchiveRule2Error](src/AmazonIamAccessAnalyzer/Errors/UpdateArchiveRule2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateArchiveRule2Error&gt;&gt; UpdateArchiveRule2AsResult(UpdateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FindingApi

> Source: [FindingApi](src/AmazonIamAccessAnalyzer/Api/FindingApi.cs)

<details>
<summary><code>Task&lt;GetFindingResponse&gt; GetFinding(GetFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified finding. GetFinding and GetFindingV2 both use access-analyzer:GetFinding in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:GetFinding action. GetFinding is supported only for external access analyzers. You must use GetFindingV2 for internal and unused access analyzers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FindingApi.GetFinding(new GetFindingRequest
    {
        Id = "some example string",
        AnalyzerArn = "some example string",
    });
    // TODO: Handle 'response' of type GetFindingResponse
}
catch (ApiException<GetFindingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FindingApi.GetFindingAsResult(new GetFindingRequest
{
    Id = "some example string",
    AnalyzerArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingRequest](src/AmazonIamAccessAnalyzer/Requests/FindingApi/GetFindingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingResponse](src/AmazonIamAccessAnalyzer/Models/GetFindingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetFindingError](src/AmazonIamAccessAnalyzer/Errors/GetFindingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingResponse, GetFindingError&gt;&gt; GetFindingAsResult(GetFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFindingsResponse&gt; ListFindings(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of findings generated by the specified analyzer. ListFindings and ListFindingsV2 both use access-analyzer:ListFindings in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:ListFindings action. To learn about filter keys that you can use to retrieve a list of findings, see IAM Access Analyzer filter keys in the IAM User Guide. ListFindings is supported only for external access analyzers. You must use ListFindingsV2 for internal and unused access analyzers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FindingApi.ListFindings(new ListFindingsRequest());
    // TODO: Handle 'response' of type ListFindingsResponse
}
catch (ApiException<ListFindingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FindingApi.ListFindingsAsResult(new ListFindingsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFindingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFindingsRequest](src/AmazonIamAccessAnalyzer/Requests/FindingApi/ListFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFindingsResponse](src/AmazonIamAccessAnalyzer/Models/ListFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListFindingsError](src/AmazonIamAccessAnalyzer/Errors/ListFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFindingsResponse, ListFindingsError&gt;&gt; ListFindingsAsResult(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateFindings(UpdateFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status for the specified findings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FindingApi.UpdateFindings(new UpdateFindingsRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateFindingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FindingApi.UpdateFindingsAsResult(new UpdateFindingsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFindingsRequest](src/AmazonIamAccessAnalyzer/Requests/FindingApi/UpdateFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[UpdateFindingsError](src/AmazonIamAccessAnalyzer/Errors/UpdateFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateFindingsError&gt;&gt; UpdateFindingsAsResult(UpdateFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIamAccessAnalyzer/Api/Operations.cs)

<details>
<summary><code>Task&lt;CreateServiceLinkedAnalyzerResponse&gt; CreateServiceLinkedAnalyzer(CreateServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a service-linked analyzer managed by an Amazon Web Services service. This operation can only be invoked by authorized Amazon Web Services services. Direct customer invocation returns AccessDeniedException. Service-linked analyzers enable Amazon Web Services services to create and manage analyzers on behalf of customers. The lifecycle of these analyzers is managed by the calling service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateServiceLinkedAnalyzer(new CreateServiceLinkedAnalyzerRequest());
    // TODO: Handle 'response' of type CreateServiceLinkedAnalyzerResponse
}
catch (ApiException<CreateServiceLinkedAnalyzerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateServiceLinkedAnalyzerAsResult(new CreateServiceLinkedAnalyzerRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateServiceLinkedAnalyzerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceLinkedAnalyzerRequest](src/AmazonIamAccessAnalyzer/Requests/Operations/CreateServiceLinkedAnalyzerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateServiceLinkedAnalyzerResponse](src/AmazonIamAccessAnalyzer/Models/CreateServiceLinkedAnalyzerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CreateServiceLinkedAnalyzerError](src/AmazonIamAccessAnalyzer/Errors/CreateServiceLinkedAnalyzerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateServiceLinkedAnalyzerResponse, CreateServiceLinkedAnalyzerError&gt;&gt; CreateServiceLinkedAnalyzerAsResult(CreateServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteServiceLinkedAnalyzer(DeleteServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a service-linked analyzer. This operation can be invoked by both authorized Amazon Web Services services and customers. When invoked by a customer, IAM Access Analyzer performs a callback to the managing service to verify whether the analyzer is still in use and can be deleted. If the service indicates the analyzer is still in use, the deletion is rejected with ConflictException.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteServiceLinkedAnalyzer(new DeleteServiceLinkedAnalyzerRequest
    {
        AnalyzerName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteServiceLinkedAnalyzerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteServiceLinkedAnalyzerAsResult(new DeleteServiceLinkedAnalyzerRequest
{
    AnalyzerName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceLinkedAnalyzerRequest](src/AmazonIamAccessAnalyzer/Requests/Operations/DeleteServiceLinkedAnalyzerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceLinkedAnalyzerError](src/AmazonIamAccessAnalyzer/Errors/DeleteServiceLinkedAnalyzerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteServiceLinkedAnalyzerError&gt;&gt; DeleteServiceLinkedAnalyzerAsResult(DeleteServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; GenerateFindingRecommendation(GenerateFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a recommendation for an unused permissions finding.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GenerateFindingRecommendation(new GenerateFindingRecommendationRequest
    {
        Id = "some example string",
        AnalyzerArn = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<GenerateFindingRecommendationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GenerateFindingRecommendationAsResult(new GenerateFindingRecommendationRequest
{
    Id = "some example string",
    AnalyzerArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateFindingRecommendationRequest](src/AmazonIamAccessAnalyzer/Requests/Operations/GenerateFindingRecommendationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GenerateFindingRecommendationError](src/AmazonIamAccessAnalyzer/Errors/GenerateFindingRecommendationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, GenerateFindingRecommendationError&gt;&gt; GenerateFindingRecommendationAsResult(GenerateFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingRecommendationResponse&gt; GetFindingRecommendation(GetFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a finding recommendation for the specified analyzer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetFindingRecommendation(new GetFindingRecommendationRequest
    {
        Id = "some example string",
        AnalyzerArn = "some example string",
    });
    // TODO: Handle 'response' of type GetFindingRecommendationResponse
}
catch (ApiException<GetFindingRecommendationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetFindingRecommendationAsResult(new GetFindingRecommendationRequest
{
    Id = "some example string",
    AnalyzerArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingRecommendationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingRecommendationRequest](src/AmazonIamAccessAnalyzer/Requests/Operations/GetFindingRecommendationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingRecommendationResponse](src/AmazonIamAccessAnalyzer/Models/GetFindingRecommendationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetFindingRecommendationError](src/AmazonIamAccessAnalyzer/Errors/GetFindingRecommendationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingRecommendationResponse, GetFindingRecommendationError&gt;&gt; GetFindingRecommendationAsResult(GetFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingV2Response&gt; GetFindingV2(GetFindingV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified finding. GetFinding and GetFindingV2 both use access-analyzer:GetFinding in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:GetFinding action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetFindingV2(new GetFindingV2Request
    {
        Id = "some example string",
        AnalyzerArn = "some example string",
    });
    // TODO: Handle 'response' of type GetFindingV2Response
}
catch (ApiException<GetFindingV2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetFindingV2AsResult(new GetFindingV2Request
{
    Id = "some example string",
    AnalyzerArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFindingV2Response
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFindingV2Request](src/AmazonIamAccessAnalyzer/Requests/Operations/GetFindingV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingV2Response](src/AmazonIamAccessAnalyzer/Models/GetFindingV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetFindingV2Error](src/AmazonIamAccessAnalyzer/Errors/GetFindingV2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFindingV2Response, GetFindingV2Error&gt;&gt; GetFindingV2AsResult(GetFindingV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFindingsV2Response&gt; ListFindingsV2(ListFindingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of findings generated by the specified analyzer. ListFindings and ListFindingsV2 both use access-analyzer:ListFindings in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:ListFindings action. To learn about filter keys that you can use to retrieve a list of findings, see IAM Access Analyzer filter keys in the IAM User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListFindingsV2(new ListFindingsV2Request());
    // TODO: Handle 'response' of type ListFindingsV2Response
}
catch (ApiException<ListFindingsV2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListFindingsV2AsResult(new ListFindingsV2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFindingsV2Response
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFindingsV2Request](src/AmazonIamAccessAnalyzer/Requests/Operations/ListFindingsV2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFindingsV2Response](src/AmazonIamAccessAnalyzer/Models/ListFindingsV2Response.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListFindingsV2Error](src/AmazonIamAccessAnalyzer/Errors/ListFindingsV2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFindingsV2Response, ListFindingsV2Error&gt;&gt; ListFindingsV2AsResult(ListFindingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policy

> Source: [Policy](src/AmazonIamAccessAnalyzer/Api/Policy.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelPolicyGeneration(CancelPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the requested policy generation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.CancelPolicyGeneration(new CancelPolicyGenerationRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelPolicyGenerationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.CancelPolicyGenerationAsResult(new CancelPolicyGenerationRequest
{
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelPolicyGenerationRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/CancelPolicyGenerationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CancelPolicyGenerationError](src/AmazonIamAccessAnalyzer/Errors/CancelPolicyGenerationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CancelPolicyGenerationError&gt;&gt; CancelPolicyGenerationAsResult(CancelPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CheckAccessNotGrantedResponse&gt; CheckAccessNotGranted(CheckAccessNotGrantedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks whether the specified access isn't allowed by a policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.CheckAccessNotGranted(new CheckAccessNotGrantedRequest
    {
        Body = new PolicyCheckAccessNotGrantedRequest
        {
            PolicyDocument = "{\"Version\":\"2012-10-17\",\"Id\":\"123\",\"Statement\":[{\"Sid\":\"AllowJohnDoe\",\"Effect\":\"Allow\",\"Principal\":{\"AWS\":\"arn:aws:iam::123456789012:user/JohnDoe\"},\"Action\":\"s3:GetObject\",\"Resource\":\"*\"}]}",
            Access = [new Access { Actions = ["s3:PutObject"] }],
            PolicyType = "RESOURCE_POLICY",
        },
    });
    // TODO: Handle 'response' of type CheckAccessNotGrantedResponse
}
catch (ApiException<CheckAccessNotGrantedError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.CheckAccessNotGrantedAsResult(new CheckAccessNotGrantedRequest
{
    Body = new PolicyCheckAccessNotGrantedRequest
    {
        PolicyDocument = "{\"Version\":\"2012-10-17\",\"Id\":\"123\",\"Statement\":[{\"Sid\":\"AllowJohnDoe\",\"Effect\":\"Allow\",\"Principal\":{\"AWS\":\"arn:aws:iam::123456789012:user/JohnDoe\"},\"Action\":\"s3:GetObject\",\"Resource\":\"*\"}]}",
        Access = [new Access { Actions = ["s3:PutObject"] }],
        PolicyType = "RESOURCE_POLICY",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CheckAccessNotGrantedResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckAccessNotGrantedRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/CheckAccessNotGrantedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CheckAccessNotGrantedResponse](src/AmazonIamAccessAnalyzer/Models/CheckAccessNotGrantedResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CheckAccessNotGrantedError](src/AmazonIamAccessAnalyzer/Errors/CheckAccessNotGrantedError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CheckAccessNotGrantedResponse, CheckAccessNotGrantedError&gt;&gt; CheckAccessNotGrantedAsResult(CheckAccessNotGrantedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CheckNoNewAccessResponse&gt; CheckNoNewAccess(CheckNoNewAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks whether new access is allowed for an updated policy when compared to the existing policy. You can find examples for reference policies and learn how to set up and run a custom policy check for new access in the IAM Access Analyzer custom policy checks samples repository on GitHub. The reference policies in this repository are meant to be passed to the existingPolicyDocument request parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.CheckNoNewAccess(new CheckNoNewAccessRequest());
    // TODO: Handle 'response' of type CheckNoNewAccessResponse
}
catch (ApiException<CheckNoNewAccessError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.CheckNoNewAccessAsResult(new CheckNoNewAccessRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CheckNoNewAccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckNoNewAccessRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/CheckNoNewAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CheckNoNewAccessResponse](src/AmazonIamAccessAnalyzer/Models/CheckNoNewAccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CheckNoNewAccessError](src/AmazonIamAccessAnalyzer/Errors/CheckNoNewAccessError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CheckNoNewAccessResponse, CheckNoNewAccessError&gt;&gt; CheckNoNewAccessAsResult(CheckNoNewAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CheckNoPublicAccessResponse&gt; CheckNoPublicAccess(CheckNoPublicAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks whether a resource policy can grant public access to the specified resource type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.CheckNoPublicAccess(new CheckNoPublicAccessRequest
    {
        Body = new PolicyCheckNoPublicAccessRequest
        {
            PolicyDocument = "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Sid\":\"Bob\",\"Effect\":\"Allow\",\"Principal\":{\"AWS\":\"arn:aws:iam::111122223333:user/JohnDoe\"},\"Action\":[\"s3:GetObject\"]}]}",
            ResourceType = "AWS::S3::Bucket",
        },
    });
    // TODO: Handle 'response' of type CheckNoPublicAccessResponse
}
catch (ApiException<CheckNoPublicAccessError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.CheckNoPublicAccessAsResult(new CheckNoPublicAccessRequest
{
    Body = new PolicyCheckNoPublicAccessRequest
    {
        PolicyDocument = "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Sid\":\"Bob\",\"Effect\":\"Allow\",\"Principal\":{\"AWS\":\"arn:aws:iam::111122223333:user/JohnDoe\"},\"Action\":[\"s3:GetObject\"]}]}",
        ResourceType = "AWS::S3::Bucket",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CheckNoPublicAccessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckNoPublicAccessRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/CheckNoPublicAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CheckNoPublicAccessResponse](src/AmazonIamAccessAnalyzer/Models/CheckNoPublicAccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[CheckNoPublicAccessError](src/AmazonIamAccessAnalyzer/Errors/CheckNoPublicAccessError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CheckNoPublicAccessResponse, CheckNoPublicAccessError&gt;&gt; CheckNoPublicAccessAsResult(CheckNoPublicAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGeneratedPolicyResponse&gt; GetGeneratedPolicy(GetGeneratedPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the policy that was generated using StartPolicyGeneration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.GetGeneratedPolicy(new GetGeneratedPolicyRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetGeneratedPolicyResponse
}
catch (ApiException<GetGeneratedPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.GetGeneratedPolicyAsResult(new GetGeneratedPolicyRequest
{
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGeneratedPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGeneratedPolicyRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/GetGeneratedPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGeneratedPolicyResponse](src/AmazonIamAccessAnalyzer/Models/GetGeneratedPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[GetGeneratedPolicyError](src/AmazonIamAccessAnalyzer/Errors/GetGeneratedPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGeneratedPolicyResponse, GetGeneratedPolicyError&gt;&gt; GetGeneratedPolicyAsResult(GetGeneratedPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyGenerationsResponse&gt; ListPolicyGenerations(ListPolicyGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the policy generations requested in the last seven days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.ListPolicyGenerations(new ListPolicyGenerationsRequest());
    // TODO: Handle 'response' of type ListPolicyGenerationsResponse
}
catch (ApiException<ListPolicyGenerationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.ListPolicyGenerationsAsResult(new ListPolicyGenerationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPolicyGenerationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyGenerationsRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/ListPolicyGenerationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyGenerationsResponse](src/AmazonIamAccessAnalyzer/Models/ListPolicyGenerationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListPolicyGenerationsError](src/AmazonIamAccessAnalyzer/Errors/ListPolicyGenerationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPolicyGenerationsResponse, ListPolicyGenerationsError&gt;&gt; ListPolicyGenerationsAsResult(ListPolicyGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartPolicyGenerationResponse&gt; StartPolicyGeneration(StartPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the policy generation request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.StartPolicyGeneration(new StartPolicyGenerationRequest());
    // TODO: Handle 'response' of type StartPolicyGenerationResponse
}
catch (ApiException<StartPolicyGenerationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.StartPolicyGenerationAsResult(new StartPolicyGenerationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartPolicyGenerationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartPolicyGenerationRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/StartPolicyGenerationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartPolicyGenerationResponse](src/AmazonIamAccessAnalyzer/Models/StartPolicyGenerationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[StartPolicyGenerationError](src/AmazonIamAccessAnalyzer/Errors/StartPolicyGenerationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartPolicyGenerationResponse, StartPolicyGenerationError&gt;&gt; StartPolicyGenerationAsResult(StartPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ValidatePolicyResponse&gt; ValidatePolicy(ValidatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Requests the validation of a policy and returns a list of findings. The findings help you identify issues and provide actionable recommendations to resolve the issue and enable you to author functional policies that meet security best practices.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.ValidatePolicy(new ValidatePolicyRequest());
    // TODO: Handle 'response' of type ValidatePolicyResponse
}
catch (ApiException<ValidatePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.ValidatePolicyAsResult(new ValidatePolicyRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ValidatePolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidatePolicyRequest](src/AmazonIamAccessAnalyzer/Requests/Policy/ValidatePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ValidatePolicyResponse](src/AmazonIamAccessAnalyzer/Models/ValidatePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ValidatePolicyError](src/AmazonIamAccessAnalyzer/Errors/ValidatePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ValidatePolicyResponse, ValidatePolicyError&gt;&gt; ValidatePolicyAsResult(ValidatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Resource

> Source: [Resource](src/AmazonIamAccessAnalyzer/Api/Resource.cs)

<details>
<summary><code>Task&lt;string&gt; StartResourceScan(StartResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Immediately starts a scan of the policies applied to the specified resource. This action is supported only for external access analyzers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resource.StartResourceScan(new StartResourceScanRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<StartResourceScanError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resource.StartResourceScanAsResult(new StartResourceScanRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartResourceScanRequest](src/AmazonIamAccessAnalyzer/Requests/Resource/StartResourceScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[StartResourceScanError](src/AmazonIamAccessAnalyzer/Errors/StartResourceScanError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, StartResourceScanError&gt;&gt; StartResourceScanAsResult(StartResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonIamAccessAnalyzer/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of tags applied to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonIamAccessAnalyzer/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonIamAccessAnalyzer/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIamAccessAnalyzer/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a tag to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonIamAccessAnalyzer/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIamAccessAnalyzer/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonIamAccessAnalyzer/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIamAccessAnalyzer/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIamAccessAnalyzer/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

