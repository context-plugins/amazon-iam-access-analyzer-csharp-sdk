<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIamAccessAnalyzer/Api/Operations.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateServiceLinkedAnalyzer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateServiceLinkedAnalyzer(CreateServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateServiceLinkedAnalyzerResponse`
- **Result**: `Task<ApiResult<CreateServiceLinkedAnalyzerResponse, CreateServiceLinkedAnalyzerError>> CreateServiceLinkedAnalyzerAsResult(CreateServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateServiceLinkedAnalyzerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServiceLinkedAnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Requests/Operations/CreateServiceLinkedAnalyzerRequest.cs` |
| `ServiceLinkedAnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Models/ServiceLinkedAnalyzerRequest.cs` |
| `CreateServiceLinkedAnalyzerResponse` | `src/AmazonIamAccessAnalyzer/Models/CreateServiceLinkedAnalyzerResponse.cs` |
| `CreateServiceLinkedAnalyzerError` | `src/AmazonIamAccessAnalyzer/Errors/CreateServiceLinkedAnalyzerError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIamAccessAnalyzer/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### DeleteServiceLinkedAnalyzer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServiceLinkedAnalyzer(DeleteServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteServiceLinkedAnalyzerError>> DeleteServiceLinkedAnalyzerAsResult(DeleteServiceLinkedAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServiceLinkedAnalyzerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceLinkedAnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Requests/Operations/DeleteServiceLinkedAnalyzerRequest.cs` |
| `DeleteServiceLinkedAnalyzerError` | `src/AmazonIamAccessAnalyzer/Errors/DeleteServiceLinkedAnalyzerError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GenerateFindingRecommendation

- **Auth**: `options.Sigv4`
- **Signature**: `GenerateFindingRecommendation(GenerateFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `AnalyzerArn`
- **Query params (wire ← C#)**: `analyzerArn` ← `AnalyzerArn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, GenerateFindingRecommendationError>> GenerateFindingRecommendationAsResult(GenerateFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GenerateFindingRecommendationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateFindingRecommendationRequest` | `src/AmazonIamAccessAnalyzer/Requests/Operations/GenerateFindingRecommendationRequest.cs` |
| `GenerateFindingRecommendationError` | `src/AmazonIamAccessAnalyzer/Errors/GenerateFindingRecommendationError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetFindingRecommendation

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingRecommendation(GetFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `AnalyzerArn`
- **Query params (wire ← C#)**: `analyzerArn` ← `AnalyzerArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetFindingRecommendationResponse`
- **Result**: `Task<ApiResult<GetFindingRecommendationResponse, GetFindingRecommendationError>> GetFindingRecommendationAsResult(GetFindingRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingRecommendationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingRecommendationRequest` | `src/AmazonIamAccessAnalyzer/Requests/Operations/GetFindingRecommendationRequest.cs` |
| `GetFindingRecommendationResponse` | `src/AmazonIamAccessAnalyzer/Models/GetFindingRecommendationResponse.cs` |
| `GetFindingRecommendationError` | `src/AmazonIamAccessAnalyzer/Errors/GetFindingRecommendationError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetFindingV2

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingV2(GetFindingV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `AnalyzerArn`
- **Query params (wire ← C#)**: `analyzerArn` ← `AnalyzerArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetFindingV2Response`
- **Result**: `Task<ApiResult<GetFindingV2Response, GetFindingV2Error>> GetFindingV2AsResult(GetFindingV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingV2Request` | `src/AmazonIamAccessAnalyzer/Requests/Operations/GetFindingV2Request.cs` |
| `GetFindingV2Response` | `src/AmazonIamAccessAnalyzer/Models/GetFindingV2Response.cs` |
| `GetFindingV2Error` | `src/AmazonIamAccessAnalyzer/Errors/GetFindingV2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListFindingsV2

- **Auth**: `options.Sigv4`
- **Signature**: `ListFindingsV2(ListFindingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFindingsV2Response`
- **Result**: `Task<ApiResult<ListFindingsV2Response, ListFindingsV2Error>> ListFindingsV2AsResult(ListFindingsV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFindingsV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindingsV2Request` | `src/AmazonIamAccessAnalyzer/Requests/Operations/ListFindingsV2Request.cs` |
| `Findingv2Request` | `src/AmazonIamAccessAnalyzer/Models/Findingv2Request.cs` |
| `ListFindingsV2Response` | `src/AmazonIamAccessAnalyzer/Models/ListFindingsV2Response.cs` |
| `ListFindingsV2Error` | `src/AmazonIamAccessAnalyzer/Errors/ListFindingsV2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

