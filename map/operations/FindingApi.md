<!-- Generated file — do not edit; regenerated with the SDK. -->

# FindingApi — operations

Accessor: `client.FindingApi` · Source: `src/AmazonIamAccessAnalyzer/Api/FindingApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetFinding

- **Auth**: `options.Sigv4`
- **Signature**: `GetFinding(GetFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `AnalyzerArn`
- **Query params (wire ← C#)**: `analyzerArn` ← `AnalyzerArn`
- **Returns**: `GetFindingResponse`
- **Result**: `Task<ApiResult<GetFindingResponse, GetFindingError>> GetFindingAsResult(GetFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingRequest` | `src/AmazonIamAccessAnalyzer/Requests/FindingApi/GetFindingRequest.cs` |
| `GetFindingResponse` | `src/AmazonIamAccessAnalyzer/Models/GetFindingResponse.cs` |
| `GetFindingError` | `src/AmazonIamAccessAnalyzer/Errors/GetFindingError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListFindings

- **Auth**: `options.Sigv4`
- **Signature**: `ListFindings(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFindingsResponse`
- **Result**: `Task<ApiResult<ListFindingsResponse, ListFindingsError>> ListFindingsAsResult(ListFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindingsRequest` | `src/AmazonIamAccessAnalyzer/Requests/FindingApi/ListFindingsRequest.cs` |
| `FindingRequest` | `src/AmazonIamAccessAnalyzer/Models/FindingRequest.cs` |
| `ListFindingsResponse` | `src/AmazonIamAccessAnalyzer/Models/ListFindingsResponse.cs` |
| `ListFindingsError` | `src/AmazonIamAccessAnalyzer/Errors/ListFindingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### UpdateFindings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFindings(UpdateFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateFindingsError>> UpdateFindingsAsResult(UpdateFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFindingsRequest` | `src/AmazonIamAccessAnalyzer/Requests/FindingApi/UpdateFindingsRequest.cs` |
| `FindingRequestUpdateFindings` | `src/AmazonIamAccessAnalyzer/Models/FindingRequestUpdateFindings.cs` |
| `UpdateFindingsError` | `src/AmazonIamAccessAnalyzer/Errors/UpdateFindingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

