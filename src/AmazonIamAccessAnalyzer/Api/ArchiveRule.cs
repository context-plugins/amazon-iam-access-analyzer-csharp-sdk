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
using AmazonIamAccessAnalyzer.Requests.ArchiveRule;

namespace AmazonIamAccessAnalyzer.Api;

public sealed class ArchiveRule
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ArchiveRule(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Apply Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApplyArchiveRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retroactively applies the archive rule to existing findings that meet the archive rule criteria.
    /// </remarks>
    public Task<string> ApplyArchiveRule(ApplyArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/archive-rule"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            ApplyArchiveRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Apply Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="ApplyArchiveRuleError"/> instance.</returns>
    /// <remarks>
    /// Retroactively applies the archive rule to existing findings that meet the archive rule criteria.
    /// </remarks>
    public Task<ApiResult<string, ApplyArchiveRuleError>> ApplyArchiveRuleAsResult(ApplyArchiveRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/archive-rule"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            ApplyArchiveRuleError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="CreateArchiveRule2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an archive rule for the specified analyzer. Archive rules automatically archive new findings that meet the criteria you define when you create the rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<string> CreateArchiveRule2(CreateArchiveRule2Request request,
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
            CreateArchiveRule2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="CreateArchiveRule2Error"/> instance.</returns>
    /// <remarks>
    /// Creates an archive rule for the specified analyzer. Archive rules automatically archive new findings that meet the criteria you define when you create the rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<ApiResult<string, CreateArchiveRule2Error>> CreateArchiveRule2AsResult(CreateArchiveRule2Request request,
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
            CreateArchiveRule2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteArchiveRule2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified archive rule.
    /// </remarks>
    public Task<string> DeleteArchiveRule2(DeleteArchiveRule2Request request,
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
            DeleteArchiveRule2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteArchiveRule2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified archive rule.
    /// </remarks>
    public Task<ApiResult<string, DeleteArchiveRule2Error>> DeleteArchiveRule2AsResult(DeleteArchiveRule2Request request,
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
            DeleteArchiveRule2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetArchiveRule2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an archive rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<GetArchiveRuleResponse> GetArchiveRule2(GetArchiveRule2Request request,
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
            GetArchiveRule2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetArchiveRuleResponse"/> of <see cref="GetArchiveRule2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an archive rule. To learn about filter keys that you can use to create an archive rule, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<ApiResult<GetArchiveRuleResponse, GetArchiveRule2Error>> GetArchiveRule2AsResult(GetArchiveRule2Request request,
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
            GetArchiveRule2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListArchiveRules2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of archive rules created for the specified analyzer.
    /// </remarks>
    public Task<ListArchiveRulesResponse> ListArchiveRules2(ListArchiveRules2Request request,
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
            ListArchiveRules2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Archive Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListArchiveRulesResponse"/> of <see cref="ListArchiveRules2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of archive rules created for the specified analyzer.
    /// </remarks>
    public Task<ApiResult<ListArchiveRulesResponse, ListArchiveRules2Error>> ListArchiveRules2AsResult(ListArchiveRules2Request request,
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
            ListArchiveRules2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateArchiveRule2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the criteria and values for the specified archive rule.
    /// </remarks>
    public Task<string> UpdateArchiveRule2(UpdateArchiveRule2Request request,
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
            UpdateArchiveRule2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Archive Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="UpdateArchiveRule2Error"/> instance.</returns>
    /// <remarks>
    /// Updates the criteria and values for the specified archive rule.
    /// </remarks>
    public Task<ApiResult<string, UpdateArchiveRule2Error>> UpdateArchiveRule2AsResult(UpdateArchiveRule2Request request,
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
            UpdateArchiveRule2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
