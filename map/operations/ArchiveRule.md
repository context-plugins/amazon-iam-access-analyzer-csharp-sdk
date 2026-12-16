<!-- Generated file — do not edit; regenerated with the SDK. -->

# ArchiveRule — operations

Accessor: `client.ArchiveRule` · Source: `src/AmazonIamAccessAnalyzer/Api/ArchiveRule.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ApplyArchiveRule

- **Auth**: `options.Sigv4`
- **Signature**: `ApplyArchiveRule(ApplyArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, ApplyArchiveRuleError>> ApplyArchiveRuleAsResult(ApplyArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ApplyArchiveRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApplyArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/ApplyArchiveRuleRequest.cs` |
| `ArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Models/ArchiveRuleRequest.cs` |
| `ApplyArchiveRuleError` | `src/AmazonIamAccessAnalyzer/Errors/ApplyArchiveRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### CreateArchiveRule2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateArchiveRule2(CreateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CreateArchiveRule2Error>> CreateArchiveRule2AsResult(CreateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateArchiveRule2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateArchiveRule2Request` | `src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/CreateArchiveRule2Request.cs` |
| `AnalyzerArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Models/AnalyzerArchiveRuleRequest.cs` |
| `CreateArchiveRule2Error` | `src/AmazonIamAccessAnalyzer/Errors/CreateArchiveRule2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIamAccessAnalyzer/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### DeleteArchiveRule2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteArchiveRule2(DeleteArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`, `RuleName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteArchiveRule2Error>> DeleteArchiveRule2AsResult(DeleteArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteArchiveRule2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteArchiveRule2Request` | `src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/DeleteArchiveRule2Request.cs` |
| `DeleteArchiveRule2Error` | `src/AmazonIamAccessAnalyzer/Errors/DeleteArchiveRule2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetArchiveRule2

- **Auth**: `options.Sigv4`
- **Signature**: `GetArchiveRule2(GetArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`, `RuleName`
- **Returns**: `GetArchiveRuleResponse`
- **Result**: `Task<ApiResult<GetArchiveRuleResponse, GetArchiveRule2Error>> GetArchiveRule2AsResult(GetArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetArchiveRule2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetArchiveRule2Request` | `src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/GetArchiveRule2Request.cs` |
| `GetArchiveRuleResponse` | `src/AmazonIamAccessAnalyzer/Models/GetArchiveRuleResponse.cs` |
| `GetArchiveRule2Error` | `src/AmazonIamAccessAnalyzer/Errors/GetArchiveRule2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListArchiveRules2

- **Auth**: `options.Sigv4`
- **Signature**: `ListArchiveRules2(ListArchiveRules2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListArchiveRulesResponse`
- **Result**: `Task<ApiResult<ListArchiveRulesResponse, ListArchiveRules2Error>> ListArchiveRules2AsResult(ListArchiveRules2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListArchiveRules2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListArchiveRules2Request` | `src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/ListArchiveRules2Request.cs` |
| `ListArchiveRulesResponse` | `src/AmazonIamAccessAnalyzer/Models/ListArchiveRulesResponse.cs` |
| `ListArchiveRules2Error` | `src/AmazonIamAccessAnalyzer/Errors/ListArchiveRules2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### UpdateArchiveRule2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateArchiveRule2(UpdateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`, `RuleName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateArchiveRule2Error>> UpdateArchiveRule2AsResult(UpdateArchiveRule2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateArchiveRule2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateArchiveRule2Request` | `src/AmazonIamAccessAnalyzer/Requests/ArchiveRule/UpdateArchiveRule2Request.cs` |
| `AnalyzerArchiveRuleRequestUpdateArchiveRule` | `src/AmazonIamAccessAnalyzer/Models/AnalyzerArchiveRuleRequestUpdateArchiveRule.cs` |
| `UpdateArchiveRule2Error` | `src/AmazonIamAccessAnalyzer/Errors/UpdateArchiveRule2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

