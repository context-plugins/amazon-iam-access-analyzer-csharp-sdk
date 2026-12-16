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
using AmazonIamAccessAnalyzer.Requests.Resource;

namespace AmazonIamAccessAnalyzer.Api;

public sealed class Resource
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Resource(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Start Resource Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartResourceScanError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Immediately starts a scan of the policies applied to the specified resource. This action is supported only for external access analyzers.
    /// </remarks>
    public Task<string> StartResourceScan(StartResourceScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resource/scan"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            StartResourceScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Resource Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="StartResourceScanError"/> instance.</returns>
    /// <remarks>
    /// Immediately starts a scan of the policies applied to the specified resource. This action is supported only for external access analyzers.
    /// </remarks>
    public Task<ApiResult<string, StartResourceScanError>> StartResourceScanAsResult(StartResourceScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/resource/scan"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            StartResourceScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
