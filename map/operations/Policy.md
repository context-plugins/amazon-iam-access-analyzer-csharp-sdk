<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policy — operations

Accessor: `client.Policy` · Source: `src/AmazonIamAccessAnalyzer/Api/Policy.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelPolicyGeneration

- **Auth**: `options.Sigv4`
- **Signature**: `CancelPolicyGeneration(CancelPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelPolicyGenerationError>> CancelPolicyGenerationAsResult(CancelPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelPolicyGenerationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelPolicyGenerationRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/CancelPolicyGenerationRequest.cs` |
| `CancelPolicyGenerationError` | `src/AmazonIamAccessAnalyzer/Errors/CancelPolicyGenerationError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### CheckAccessNotGranted

- **Auth**: `options.Sigv4`
- **Signature**: `CheckAccessNotGranted(CheckAccessNotGrantedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CheckAccessNotGrantedResponse`
- **Result**: `Task<ApiResult<CheckAccessNotGrantedResponse, CheckAccessNotGrantedError>> CheckAccessNotGrantedAsResult(CheckAccessNotGrantedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CheckAccessNotGrantedError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetUnprocessableEntityException([NotNullWhen(true)] out UnprocessableEntityException? value)` [422] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckAccessNotGrantedRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/CheckAccessNotGrantedRequest.cs` |
| `PolicyCheckAccessNotGrantedRequest` | `src/AmazonIamAccessAnalyzer/Models/PolicyCheckAccessNotGrantedRequest.cs` |
| `CheckAccessNotGrantedResponse` | `src/AmazonIamAccessAnalyzer/Models/CheckAccessNotGrantedResponse.cs` |
| `CheckAccessNotGrantedError` | `src/AmazonIamAccessAnalyzer/Errors/CheckAccessNotGrantedError.cs` |
| `InvalidParameterException` | `src/AmazonIamAccessAnalyzer/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `UnprocessableEntityException` | `src/AmazonIamAccessAnalyzer/Models/UnprocessableEntityException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### CheckNoNewAccess

- **Auth**: `options.Sigv4`
- **Signature**: `CheckNoNewAccess(CheckNoNewAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CheckNoNewAccessResponse`
- **Result**: `Task<ApiResult<CheckNoNewAccessResponse, CheckNoNewAccessError>> CheckNoNewAccessAsResult(CheckNoNewAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CheckNoNewAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetUnprocessableEntityException([NotNullWhen(true)] out UnprocessableEntityException? value)` [422] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckNoNewAccessRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/CheckNoNewAccessRequest.cs` |
| `PolicyCheckNoNewAccessRequest` | `src/AmazonIamAccessAnalyzer/Models/PolicyCheckNoNewAccessRequest.cs` |
| `CheckNoNewAccessResponse` | `src/AmazonIamAccessAnalyzer/Models/CheckNoNewAccessResponse.cs` |
| `CheckNoNewAccessError` | `src/AmazonIamAccessAnalyzer/Errors/CheckNoNewAccessError.cs` |
| `InvalidParameterException` | `src/AmazonIamAccessAnalyzer/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `UnprocessableEntityException` | `src/AmazonIamAccessAnalyzer/Models/UnprocessableEntityException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### CheckNoPublicAccess

- **Auth**: `options.Sigv4`
- **Signature**: `CheckNoPublicAccess(CheckNoPublicAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CheckNoPublicAccessResponse`
- **Result**: `Task<ApiResult<CheckNoPublicAccessResponse, CheckNoPublicAccessError>> CheckNoPublicAccessAsResult(CheckNoPublicAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CheckNoPublicAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetUnprocessableEntityException([NotNullWhen(true)] out UnprocessableEntityException? value)` [422] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckNoPublicAccessRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/CheckNoPublicAccessRequest.cs` |
| `PolicyCheckNoPublicAccessRequest` | `src/AmazonIamAccessAnalyzer/Models/PolicyCheckNoPublicAccessRequest.cs` |
| `CheckNoPublicAccessResponse` | `src/AmazonIamAccessAnalyzer/Models/CheckNoPublicAccessResponse.cs` |
| `CheckNoPublicAccessError` | `src/AmazonIamAccessAnalyzer/Errors/CheckNoPublicAccessError.cs` |
| `InvalidParameterException` | `src/AmazonIamAccessAnalyzer/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `UnprocessableEntityException` | `src/AmazonIamAccessAnalyzer/Models/UnprocessableEntityException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetGeneratedPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetGeneratedPolicy(GetGeneratedPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `includeResourcePlaceholders` ← `IncludeResourcePlaceholders`, `includeServiceLevelTemplate` ← `IncludeServiceLevelTemplate`
- **Returns**: `GetGeneratedPolicyResponse`
- **Result**: `Task<ApiResult<GetGeneratedPolicyResponse, GetGeneratedPolicyError>> GetGeneratedPolicyAsResult(GetGeneratedPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGeneratedPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGeneratedPolicyRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/GetGeneratedPolicyRequest.cs` |
| `GetGeneratedPolicyResponse` | `src/AmazonIamAccessAnalyzer/Models/GetGeneratedPolicyResponse.cs` |
| `GetGeneratedPolicyError` | `src/AmazonIamAccessAnalyzer/Errors/GetGeneratedPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListPolicyGenerations

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyGenerations(ListPolicyGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `principalArn` ← `PrincipalArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPolicyGenerationsResponse`
- **Result**: `Task<ApiResult<ListPolicyGenerationsResponse, ListPolicyGenerationsError>> ListPolicyGenerationsAsResult(ListPolicyGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPolicyGenerationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyGenerationsRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/ListPolicyGenerationsRequest.cs` |
| `ListPolicyGenerationsResponse` | `src/AmazonIamAccessAnalyzer/Models/ListPolicyGenerationsResponse.cs` |
| `ListPolicyGenerationsError` | `src/AmazonIamAccessAnalyzer/Errors/ListPolicyGenerationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### StartPolicyGeneration

- **Auth**: `options.Sigv4`
- **Signature**: `StartPolicyGeneration(StartPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartPolicyGenerationResponse`
- **Result**: `Task<ApiResult<StartPolicyGenerationResponse, StartPolicyGenerationError>> StartPolicyGenerationAsResult(StartPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartPolicyGenerationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartPolicyGenerationRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/StartPolicyGenerationRequest.cs` |
| `PolicyGenerationRequest` | `src/AmazonIamAccessAnalyzer/Models/PolicyGenerationRequest.cs` |
| `StartPolicyGenerationResponse` | `src/AmazonIamAccessAnalyzer/Models/StartPolicyGenerationResponse.cs` |
| `StartPolicyGenerationError` | `src/AmazonIamAccessAnalyzer/Errors/StartPolicyGenerationError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIamAccessAnalyzer/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ValidatePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `ValidatePolicy(ValidatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ValidatePolicyResponse`
- **Result**: `Task<ApiResult<ValidatePolicyResponse, ValidatePolicyError>> ValidatePolicyAsResult(ValidatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ValidatePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidatePolicyRequest` | `src/AmazonIamAccessAnalyzer/Requests/Policy/ValidatePolicyRequest.cs` |
| `PolicyValidationRequest` | `src/AmazonIamAccessAnalyzer/Models/PolicyValidationRequest.cs` |
| `ValidatePolicyResponse` | `src/AmazonIamAccessAnalyzer/Models/ValidatePolicyResponse.cs` |
| `ValidatePolicyError` | `src/AmazonIamAccessAnalyzer/Errors/ValidatePolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

