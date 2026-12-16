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
using AmazonIamAccessAnalyzer.Requests.AccessPreviewApi;

namespace AmazonIamAccessAnalyzer.Api;

public sealed class AccessPreviewApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AccessPreviewApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Access Preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAccessPreviewResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAccessPreviewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an access preview that allows you to preview IAM Access Analyzer findings for your resource before deploying resource permissions.
    /// </remarks>
    public Task<CreateAccessPreviewResponse> CreateAccessPreview(CreateAccessPreviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/access-preview"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAccessPreviewResponse>(),
            CreateAccessPreviewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Access Preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAccessPreviewResponse"/> of <see cref="CreateAccessPreviewError"/> instance.</returns>
    /// <remarks>
    /// Creates an access preview that allows you to preview IAM Access Analyzer findings for your resource before deploying resource permissions.
    /// </remarks>
    public Task<ApiResult<CreateAccessPreviewResponse, CreateAccessPreviewError>> CreateAccessPreviewAsResult(CreateAccessPreviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/access-preview"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAccessPreviewResponse>(),
            CreateAccessPreviewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Access Preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAccessPreviewResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPreviewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an access preview for the specified analyzer.
    /// </remarks>
    public Task<GetAccessPreviewResponse> GetAccessPreview(GetAccessPreviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/access-preview/{accessPreviewId}"),
            [new TemplateParam("accessPreviewId", request.AccessPreviewId)],
            [new Param("analyzerArn", request.AnalyzerArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAccessPreviewResponse>(),
            GetAccessPreviewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Access Preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAccessPreviewResponse"/> of <see cref="GetAccessPreviewError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about an access preview for the specified analyzer.
    /// </remarks>
    public Task<ApiResult<GetAccessPreviewResponse, GetAccessPreviewError>> GetAccessPreviewAsResult(GetAccessPreviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/access-preview/{accessPreviewId}"),
            [new TemplateParam("accessPreviewId", request.AccessPreviewId)],
            [new Param("analyzerArn", request.AnalyzerArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAccessPreviewResponse>(),
            GetAccessPreviewError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Access Preview Findings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAccessPreviewFindingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccessPreviewFindingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of access preview findings generated by the specified access preview.
    /// </remarks>
    public Task<ListAccessPreviewFindingsResponse> ListAccessPreviewFindings(ListAccessPreviewFindingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/access-preview/{accessPreviewId}"),
            [new TemplateParam("accessPreviewId", request.AccessPreviewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAccessPreviewFindingsResponse>(),
            ListAccessPreviewFindingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Access Preview Findings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAccessPreviewFindingsResponse"/> of <see cref="ListAccessPreviewFindingsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of access preview findings generated by the specified access preview.
    /// </remarks>
    public Task<ApiResult<ListAccessPreviewFindingsResponse, ListAccessPreviewFindingsError>> ListAccessPreviewFindingsAsResult(ListAccessPreviewFindingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/access-preview/{accessPreviewId}"),
            [new TemplateParam("accessPreviewId", request.AccessPreviewId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAccessPreviewFindingsResponse>(),
            ListAccessPreviewFindingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Access Previews
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAccessPreviewsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccessPreviewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of access previews for the specified analyzer.
    /// </remarks>
    public Task<ListAccessPreviewsResponse> ListAccessPreviews(ListAccessPreviewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/access-preview"),
            [],
            [
                new Param("analyzerArn", request.AnalyzerArn),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAccessPreviewsResponse>(),
            ListAccessPreviewsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Access Previews
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAccessPreviewsResponse"/> of <see cref="ListAccessPreviewsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of access previews for the specified analyzer.
    /// </remarks>
    public Task<ApiResult<ListAccessPreviewsResponse, ListAccessPreviewsError>> ListAccessPreviewsAsResult(ListAccessPreviewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/access-preview"),
            [],
            [
                new Param("analyzerArn", request.AnalyzerArn),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAccessPreviewsResponse>(),
            ListAccessPreviewsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
