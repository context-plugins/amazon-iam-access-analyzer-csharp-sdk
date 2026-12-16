<!-- Generated file — do not edit; regenerated with the SDK. -->

# AnalyzedResourceApi — operations

Accessor: `client.AnalyzedResourceApi` · Source: `src/AmazonIamAccessAnalyzer/Api/AnalyzedResourceApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAnalyzedResource

- **Auth**: `options.Sigv4`
- **Signature**: `GetAnalyzedResource(GetAnalyzedResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerArn`, `ResourceArn`
- **Query params (wire ← C#)**: `analyzerArn` ← `AnalyzerArn`, `resourceArn` ← `ResourceArn`
- **Returns**: `GetAnalyzedResourceResponse`
- **Result**: `Task<ApiResult<GetAnalyzedResourceResponse, GetAnalyzedResourceError>> GetAnalyzedResourceAsResult(GetAnalyzedResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAnalyzedResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnalyzedResourceRequest` | `src/AmazonIamAccessAnalyzer/Requests/AnalyzedResourceApi/GetAnalyzedResourceRequest.cs` |
| `GetAnalyzedResourceResponse` | `src/AmazonIamAccessAnalyzer/Models/GetAnalyzedResourceResponse.cs` |
| `GetAnalyzedResourceError` | `src/AmazonIamAccessAnalyzer/Errors/GetAnalyzedResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListAnalyzedResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnalyzedResources(ListAnalyzedResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAnalyzedResourcesResponse`
- **Result**: `Task<ApiResult<ListAnalyzedResourcesResponse, ListAnalyzedResourcesError>> ListAnalyzedResourcesAsResult(ListAnalyzedResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnalyzedResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnalyzedResourcesRequest` | `src/AmazonIamAccessAnalyzer/Requests/AnalyzedResourceApi/ListAnalyzedResourcesRequest.cs` |
| `AnalyzedResourceRequest` | `src/AmazonIamAccessAnalyzer/Models/AnalyzedResourceRequest.cs` |
| `ListAnalyzedResourcesResponse` | `src/AmazonIamAccessAnalyzer/Models/ListAnalyzedResourcesResponse.cs` |
| `ListAnalyzedResourcesError` | `src/AmazonIamAccessAnalyzer/Errors/ListAnalyzedResourcesError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

