<!-- Generated file — do not edit; regenerated with the SDK. -->

# Resource — operations

Accessor: `client.Resource` · Source: `src/AmazonIamAccessAnalyzer/Api/Resource.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### StartResourceScan

- **Auth**: `options.Sigv4`
- **Signature**: `StartResourceScan(StartResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, StartResourceScanError>> StartResourceScanAsResult(StartResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartResourceScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartResourceScanRequest` | `src/AmazonIamAccessAnalyzer/Requests/Resource/StartResourceScanRequest.cs` |
| `ResourceScanRequest` | `src/AmazonIamAccessAnalyzer/Models/ResourceScanRequest.cs` |
| `StartResourceScanError` | `src/AmazonIamAccessAnalyzer/Errors/StartResourceScanError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

