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
using AmazonIamAccessAnalyzer.Requests.AnalyzedResourceApi;

namespace AmazonIamAccessAnalyzer.Api;

public sealed class AnalyzedResourceApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AnalyzedResourceApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Analyzed Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAnalyzedResourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAnalyzedResourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a resource that was analyzed. This action is supported only for external access analyzers.
    /// </remarks>
    public Task<GetAnalyzedResourceResponse> GetAnalyzedResource(GetAnalyzedResourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzed-resource"),
            [],
            [new Param("analyzerArn", request.AnalyzerArn), new Param("resourceArn", request.ResourceArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAnalyzedResourceResponse>(),
            GetAnalyzedResourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Analyzed Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAnalyzedResourceResponse"/> of <see cref="GetAnalyzedResourceError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a resource that was analyzed. This action is supported only for external access analyzers.
    /// </remarks>
    public Task<ApiResult<GetAnalyzedResourceResponse, GetAnalyzedResourceError>> GetAnalyzedResourceAsResult(GetAnalyzedResourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzed-resource"),
            [],
            [new Param("analyzerArn", request.AnalyzerArn), new Param("resourceArn", request.ResourceArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAnalyzedResourceResponse>(),
            GetAnalyzedResourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analyzed Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnalyzedResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnalyzedResourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of resources of the specified type that have been analyzed by the specified analyzer.
    /// </remarks>
    public Task<ListAnalyzedResourcesResponse> ListAnalyzedResources(ListAnalyzedResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyzed-resource"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAnalyzedResourcesResponse>(),
            ListAnalyzedResourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analyzed Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAnalyzedResourcesResponse"/> of <see cref="ListAnalyzedResourcesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of resources of the specified type that have been analyzed by the specified analyzer.
    /// </remarks>
    public Task<ApiResult<ListAnalyzedResourcesResponse, ListAnalyzedResourcesError>> ListAnalyzedResourcesAsResult(ListAnalyzedResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analyzed-resource"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAnalyzedResourcesResponse>(),
            ListAnalyzedResourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
