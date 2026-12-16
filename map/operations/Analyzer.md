<!-- Generated file — do not edit; regenerated with the SDK. -->

# Analyzer — operations

Accessor: `client.Analyzer` · Source: `src/AmazonIamAccessAnalyzer/Api/Analyzer.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAnalyzer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAnalyzer(CreateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAnalyzerResponse`
- **Result**: `Task<ApiResult<CreateAnalyzerResponse, CreateAnalyzerError>> CreateAnalyzerAsResult(CreateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAnalyzerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/CreateAnalyzerRequest.cs` |
| `AnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Models/AnalyzerRequest.cs` |
| `CreateAnalyzerResponse` | `src/AmazonIamAccessAnalyzer/Models/CreateAnalyzerResponse.cs` |
| `CreateAnalyzerError` | `src/AmazonIamAccessAnalyzer/Errors/CreateAnalyzerError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIamAccessAnalyzer/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### CreateArchiveRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateArchiveRule(CreateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CreateArchiveRuleError>> CreateArchiveRuleAsResult(CreateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateArchiveRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/CreateArchiveRuleRequest.cs` |
| `AnalyzerArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Models/AnalyzerArchiveRuleRequest.cs` |
| `CreateArchiveRuleError` | `src/AmazonIamAccessAnalyzer/Errors/CreateArchiveRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIamAccessAnalyzer/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### DeleteAnalyzer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnalyzer(DeleteAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteAnalyzerError>> DeleteAnalyzerAsResult(DeleteAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAnalyzerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/DeleteAnalyzerRequest.cs` |
| `DeleteAnalyzerError` | `src/AmazonIamAccessAnalyzer/Errors/DeleteAnalyzerError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### DeleteArchiveRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteArchiveRule(DeleteArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`, `RuleName`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteArchiveRuleError>> DeleteArchiveRuleAsResult(DeleteArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteArchiveRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/DeleteArchiveRuleRequest.cs` |
| `DeleteArchiveRuleError` | `src/AmazonIamAccessAnalyzer/Errors/DeleteArchiveRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetAnalyzer

- **Auth**: `options.Sigv4`
- **Signature**: `GetAnalyzer(GetAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Returns**: `GetAnalyzerResponse`
- **Result**: `Task<ApiResult<GetAnalyzerResponse, GetAnalyzerError>> GetAnalyzerAsResult(GetAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAnalyzerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/GetAnalyzerRequest.cs` |
| `GetAnalyzerResponse` | `src/AmazonIamAccessAnalyzer/Models/GetAnalyzerResponse.cs` |
| `GetAnalyzerError` | `src/AmazonIamAccessAnalyzer/Errors/GetAnalyzerError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetArchiveRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetArchiveRule(GetArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`, `RuleName`
- **Returns**: `GetArchiveRuleResponse`
- **Result**: `Task<ApiResult<GetArchiveRuleResponse, GetArchiveRuleError>> GetArchiveRuleAsResult(GetArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetArchiveRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/GetArchiveRuleRequest.cs` |
| `GetArchiveRuleResponse` | `src/AmazonIamAccessAnalyzer/Models/GetArchiveRuleResponse.cs` |
| `GetArchiveRuleError` | `src/AmazonIamAccessAnalyzer/Errors/GetArchiveRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### GetFindingsStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingsStatistics(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetFindingsStatisticsResponse`
- **Result**: `Task<ApiResult<GetFindingsStatisticsResponse, GetFindingsStatisticsError>> GetFindingsStatisticsAsResult(GetFindingsStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingsStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingsStatisticsRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/GetFindingsStatisticsRequest.cs` |
| `AnalyzerFindingsStatisticsRequest` | `src/AmazonIamAccessAnalyzer/Models/AnalyzerFindingsStatisticsRequest.cs` |
| `GetFindingsStatisticsResponse` | `src/AmazonIamAccessAnalyzer/Models/GetFindingsStatisticsResponse.cs` |
| `GetFindingsStatisticsError` | `src/AmazonIamAccessAnalyzer/Errors/GetFindingsStatisticsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListAnalyzers

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnalyzers(ListAnalyzersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `type` ← `Type`
- **Returns**: `ListAnalyzersResponse`
- **Result**: `Task<ApiResult<ListAnalyzersResponse, ListAnalyzersError>> ListAnalyzersAsResult(ListAnalyzersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnalyzersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnalyzersRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/ListAnalyzersRequest.cs` |
| `ListAnalyzersResponse` | `src/AmazonIamAccessAnalyzer/Models/ListAnalyzersResponse.cs` |
| `ListAnalyzersError` | `src/AmazonIamAccessAnalyzer/Errors/ListAnalyzersError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### ListArchiveRules

- **Auth**: `options.Sigv4`
- **Signature**: `ListArchiveRules(ListArchiveRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListArchiveRulesResponse`
- **Result**: `Task<ApiResult<ListArchiveRulesResponse, ListArchiveRulesError>> ListArchiveRulesAsResult(ListArchiveRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListArchiveRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListArchiveRulesRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/ListArchiveRulesRequest.cs` |
| `ListArchiveRulesResponse` | `src/AmazonIamAccessAnalyzer/Models/ListArchiveRulesResponse.cs` |
| `ListArchiveRulesError` | `src/AmazonIamAccessAnalyzer/Errors/ListArchiveRulesError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### UpdateAnalyzer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAnalyzer(UpdateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`
- **Returns**: `UpdateAnalyzerResponse`
- **Result**: `Task<ApiResult<UpdateAnalyzerResponse, UpdateAnalyzerError>> UpdateAnalyzerAsResult(UpdateAnalyzerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAnalyzerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnalyzerRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/UpdateAnalyzerRequest.cs` |
| `UpdateAnalyzerResponse` | `src/AmazonIamAccessAnalyzer/Models/UpdateAnalyzerResponse.cs` |
| `UpdateAnalyzerError` | `src/AmazonIamAccessAnalyzer/Errors/UpdateAnalyzerError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIamAccessAnalyzer/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

### UpdateArchiveRule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateArchiveRule(UpdateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AnalyzerName`, `RuleName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UpdateArchiveRuleError>> UpdateArchiveRuleAsResult(UpdateArchiveRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateArchiveRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateArchiveRuleRequest` | `src/AmazonIamAccessAnalyzer/Requests/Analyzer/UpdateArchiveRuleRequest.cs` |
| `AnalyzerArchiveRuleRequestUpdateArchiveRule` | `src/AmazonIamAccessAnalyzer/Models/AnalyzerArchiveRuleRequestUpdateArchiveRule.cs` |
| `UpdateArchiveRuleError` | `src/AmazonIamAccessAnalyzer/Errors/UpdateArchiveRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonIamAccessAnalyzer/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIamAccessAnalyzer/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIamAccessAnalyzer/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIamAccessAnalyzer/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIamAccessAnalyzer/Models/InternalServerException.cs` |

