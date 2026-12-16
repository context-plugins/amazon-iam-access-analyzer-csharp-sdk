<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessPreviewApi — operations

Accessor: `client.AccessPreviewApi` · Source: `src/AmazonIamAccessAnalyzer/Api/AccessPreviewApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessPreview

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessPreview(CreateAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAccessPreviewResponse`
- **Result**: `Task<ApiResult<CreateAccessPreviewResponse, CreateAccessPreviewError>> CreateAccessPreviewAsResult(CreateAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessPreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessPreviewRequest` | `src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/CreateAccessPreviewRequest.cs` |
| `AccessPreviewRequest` | `src/AmazonIamAccessAnalyzer/Models/AccessPreviewRequest.cs` |
| `CreateAccessPreviewResponse` | `src/AmazonIamAccessAnalyzer/Models/CreateAccessPreviewResponse.cs` |
| `CreateAccessPreviewError` | `src/AmazonIamAccessAnalyzer/Errors/CreateAccessPreviewError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIamAccessAnalyzer/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetAccessPreview

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccessPreview(GetAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessPreviewId`, `AnalyzerArn`
- **Query params (wire ← C#)**: `analyzerArn` ← `AnalyzerArn`
- **Returns**: `GetAccessPreviewResponse`
- **Result**: `Task<ApiResult<GetAccessPreviewResponse, GetAccessPreviewError>> GetAccessPreviewAsResult(GetAccessPreviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessPreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPreviewRequest` | `src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/GetAccessPreviewRequest.cs` |
| `GetAccessPreviewResponse` | `src/AmazonIamAccessAnalyzer/Models/GetAccessPreviewResponse.cs` |
| `GetAccessPreviewError` | `src/AmazonIamAccessAnalyzer/Errors/GetAccessPreviewError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListAccessPreviewFindings

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessPreviewFindings(ListAccessPreviewFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessPreviewId`
- **Returns**: `ListAccessPreviewFindingsResponse`
- **Result**: `Task<ApiResult<ListAccessPreviewFindingsResponse, ListAccessPreviewFindingsError>> ListAccessPreviewFindingsAsResult(ListAccessPreviewFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessPreviewFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessPreviewFindingsRequest` | `src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/ListAccessPreviewFindingsRequest.cs` |
| `AccessPreviewRequestListAccessPreviewFindings` | `src/AmazonIamAccessAnalyzer/Models/AccessPreviewRequestListAccessPreviewFindings.cs` |
| `ListAccessPreviewFindingsResponse` | `src/AmazonIamAccessAnalyzer/Models/ListAccessPreviewFindingsResponse.cs` |
| `ListAccessPreviewFindingsError` | `src/AmazonIamAccessAnalyzer/Errors/ListAccessPreviewFindingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListAccessPreviews

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessPreviews(ListAccessPreviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerArn`
- **Query params (wire ← C#)**: `analyzerArn` ← `AnalyzerArn`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAccessPreviewsResponse`
- **Result**: `Task<ApiResult<ListAccessPreviewsResponse, ListAccessPreviewsError>> ListAccessPreviewsAsResult(ListAccessPreviewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessPreviewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessPreviewsRequest` | `src/AmazonIamAccessAnalyzer/Requests/AccessPreviewApi/ListAccessPreviewsRequest.cs` |
| `ListAccessPreviewsResponse` | `src/AmazonIamAccessAnalyzer/Models/ListAccessPreviewsResponse.cs` |
| `ListAccessPreviewsError` | `src/AmazonIamAccessAnalyzer/Errors/ListAccessPreviewsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

