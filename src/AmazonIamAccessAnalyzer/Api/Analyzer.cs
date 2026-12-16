using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIamAccessAnalyzer.Core;
using AmazonIamAccessAnalyzer.Core.Exceptions;
using AmazonIamAccessAnalyzer.Core.Models;
using AmazonIamAccessAnalyzer.Core.Request;
using AmazonIamAccessAnalyzer.Core.Response;
using AmazonIamAccessAnalyzer.Errors;
using AmazonIamAccessAnalyzer.Models;
using AmazonIamAccessAnalyzer.Requests.Analyzer;

namespace AmazonIamAccessAnalyzer.Api;

public sealed class Analyzer
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Analyzer(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAnalyzerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAnalyzerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an analyzer for your account.
    /// </remarks>
    public Task<CreateAnalyzerResponse> CreateAnalyzer(CreateAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAnalyzerResponse>(),
            CreateAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAnalyzerResponse"/> of <see cref="CreateAnalyzerError"/> instance.</returns>
    /// <remarks>
    /// Creates an analyzer for your account.
    /// </remarks>
    public Task<ApiResult<CreateAnalyzerResponse, CreateAnalyzerError>> CreateAnalyzerAsResult(CreateAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAnalyzerResponse>(),
            CreateAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateArchiveRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an archive rule for the specified analyzer. Archive rules automatically archive new findings that meet the criteria you define when you create the rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<string> CreateArchiveRule(CreateArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}/archive-rule"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CreateArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="CreateArchiveRuleError"/> instance.</returns>
    /// <remarks>
    /// Creates an archive rule for the specified analyzer. Archive rules automatically archive new findings that meet the criteria you define when you create the rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<ApiResult<string, CreateArchiveRuleError>> CreateArchiveRuleAsResult(CreateArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}/archive-rule"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CreateArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAnalyzerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified analyzer. When you delete an analyzer, IAM Access Analyzer is disabled for the account or organization in the current or specific Region. All findings that were generated by the analyzer are deleted. You cannot undo this action.
    /// </remarks>
    public Task<string> DeleteAnalyzer(DeleteAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteAnalyzerError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified analyzer. When you delete an analyzer, IAM Access Analyzer is disabled for the account or organization in the current or specific Region. All findings that were generated by the analyzer are deleted. You cannot undo this action.
    /// </remarks>
    public Task<ApiResult<string, DeleteAnalyzerError>> DeleteAnalyzerAsResult(DeleteAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteArchiveRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified archive rule.
    /// </remarks>
    public Task<string> DeleteArchiveRule(DeleteArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}/archive-rule/{ruleName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName), new TemplateParam("ruleName", request.RuleName)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteArchiveRuleError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified archive rule.
    /// </remarks>
    public Task<ApiResult<string, DeleteArchiveRuleError>> DeleteArchiveRuleAsResult(DeleteArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}/archive-rule/{ruleName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName), new TemplateParam("ruleName", request.RuleName)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAnalyzerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAnalyzerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about the specified analyzer.
    /// </remarks>
    public Task<GetAnalyzerResponse> GetAnalyzer(GetAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAnalyzerResponse>(),
            GetAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAnalyzerResponse"/> of <see cref="GetAnalyzerError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about the specified analyzer.
    /// </remarks>
    public Task<ApiResult<GetAnalyzerResponse, GetAnalyzerError>> GetAnalyzerAsResult(GetAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAnalyzerResponse>(),
            GetAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetArchiveRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetArchiveRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an archive rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<GetArchiveRuleResponse> GetArchiveRule(GetArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}/archive-rule/{ruleName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName), new TemplateParam("ruleName", request.RuleName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetArchiveRuleResponse>(),
            GetArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetArchiveRuleResponse"/> of <see cref="GetArchiveRuleError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an archive rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<ApiResult<GetArchiveRuleResponse, GetArchiveRuleError>> GetArchiveRuleAsResult(GetArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}/archive-rule/{ruleName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName), new TemplateParam("ruleName", request.RuleName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetArchiveRuleResponse>(),
            GetArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Findings Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFindingsStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFindingsStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of aggregated finding statistics for an external access or unused access analyzer.
    /// </remarks>
    public Task<GetFindingsStatisticsResponse> GetFindingsStatistics(GetFindingsStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/findings/statistics"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetFindingsStatisticsResponse>(),
            GetFindingsStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Findings Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetFindingsStatisticsResponse"/> of <see cref="GetFindingsStatisticsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of aggregated finding statistics for an external access or unused access analyzer.
    /// </remarks>
    public Task<ApiResult<GetFindingsStatisticsResponse, GetFindingsStatisticsError>> GetFindingsStatisticsAsResult(GetFindingsStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/findings/statistics"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetFindingsStatisticsResponse>(),
            GetFindingsStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analyzers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnalyzersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnalyzersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of analyzers.
    /// </remarks>
    public Task<ListAnalyzersResponse> ListAnalyzers(ListAnalyzersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("type", request.Type),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAnalyzersResponse>(),
            ListAnalyzersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analyzers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAnalyzersResponse"/> of <see cref="ListAnalyzersError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of analyzers.
    /// </remarks>
    public Task<ApiResult<ListAnalyzersResponse, ListAnalyzersError>> ListAnalyzersAsResult(ListAnalyzersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("type", request.Type),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAnalyzersResponse>(),
            ListAnalyzersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Archive Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListArchiveRulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListArchiveRulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of archive rules created for the specified analyzer.
    /// </remarks>
    public Task<ListArchiveRulesResponse> ListArchiveRules(ListArchiveRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}/archive-rule"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListArchiveRulesResponse>(),
            ListArchiveRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Archive Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListArchiveRulesResponse"/> of <see cref="ListArchiveRulesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of archive rules created for the specified analyzer.
    /// </remarks>
    public Task<ApiResult<ListArchiveRulesResponse, ListArchiveRulesError>> ListArchiveRulesAsResult(ListArchiveRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}/archive-rule"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListArchiveRulesResponse>(),
            ListArchiveRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAnalyzerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAnalyzerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies the configuration of an existing analyzer. This action is not supported for external access analyzers.
    /// </remarks>
    public Task<UpdateAnalyzerResponse> UpdateAnalyzer(UpdateAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAnalyzerResponse>(),
            UpdateAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAnalyzerResponse"/> of <see cref="UpdateAnalyzerError"/> instance.</returns>
    /// <remarks>
    /// Modifies the configuration of an existing analyzer. This action is not supported for external access analyzers.
    /// </remarks>
    public Task<ApiResult<UpdateAnalyzerResponse, UpdateAnalyzerError>> UpdateAnalyzerAsResult(UpdateAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAnalyzerResponse>(),
            UpdateAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateArchiveRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the criteria and values for the specified archive rule.
    /// </remarks>
    public Task<string> UpdateArchiveRule(UpdateArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzer/{analyzerName}/archive-rule/{ruleName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName), new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateArchiveRuleError"/> instance.</returns>
    /// <remarks>
    /// Updates the criteria and values for the specified archive rule.
    /// </remarks>
    public Task<ApiResult<string, UpdateArchiveRuleError>> UpdateArchiveRuleAsResult(UpdateArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzer/{analyzerName}/archive-rule/{ruleName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName), new TemplateParam("ruleName", request.RuleName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
