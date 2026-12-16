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
using AmazonIamAccessAnalyzer.Requests.Operations;

namespace AmazonIamAccessAnalyzer.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Service Linked Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateServiceLinkedAnalyzerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateServiceLinkedAnalyzerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a service-linked analyzer managed by an Amazon Web Services service. This operation can only be invoked by authorized Amazon Web Services services. Direct customer invocation returns AccessDeniedException. Service-linked analyzers enable Amazon Web Services services to create and manage analyzers on behalf of customers. The lifecycle of these analyzers is managed by the calling service.
    /// </remarks>
    public Task<CreateServiceLinkedAnalyzerResponse> CreateServiceLinkedAnalyzer(CreateServiceLinkedAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/service-linked-analyzer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateServiceLinkedAnalyzerResponse>(),
            CreateServiceLinkedAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Service Linked Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateServiceLinkedAnalyzerResponse"/> of <see cref="CreateServiceLinkedAnalyzerError"/> instance.</returns>
    /// <remarks>
    /// Creates a service-linked analyzer managed by an Amazon Web Services service. This operation can only be invoked by authorized Amazon Web Services services. Direct customer invocation returns AccessDeniedException. Service-linked analyzers enable Amazon Web Services services to create and manage analyzers on behalf of customers. The lifecycle of these analyzers is managed by the calling service.
    /// </remarks>
    public Task<ApiResult<CreateServiceLinkedAnalyzerResponse, CreateServiceLinkedAnalyzerError>> CreateServiceLinkedAnalyzerAsResult(CreateServiceLinkedAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/service-linked-analyzer"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateServiceLinkedAnalyzerResponse>(),
            CreateServiceLinkedAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Service Linked Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteServiceLinkedAnalyzerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a service-linked analyzer. This operation can be invoked by both authorized Amazon Web Services services and customers. When invoked by a customer, IAM Access Analyzer performs a callback to the managing service to verify whether the analyzer is still in use and can be deleted. If the service indicates the analyzer is still in use, the deletion is rejected with ConflictException.
    /// </remarks>
    public Task<string> DeleteServiceLinkedAnalyzer(DeleteServiceLinkedAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/service-linked-analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteServiceLinkedAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Service Linked Analyzer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteServiceLinkedAnalyzerError"/> instance.</returns>
    /// <remarks>
    /// Deletes a service-linked analyzer. This operation can be invoked by both authorized Amazon Web Services services and customers. When invoked by a customer, IAM Access Analyzer performs a callback to the managing service to verify whether the analyzer is still in use and can be deleted. If the service indicates the analyzer is still in use, the deletion is rejected with ConflictException.
    /// </remarks>
    public Task<ApiResult<string, DeleteServiceLinkedAnalyzerError>> DeleteServiceLinkedAnalyzerAsResult(DeleteServiceLinkedAnalyzerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/service-linked-analyzer/{analyzerName}"),
            [new TemplateParam("analyzerName", request.AnalyzerName)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteServiceLinkedAnalyzerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate Finding Recommendation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateFindingRecommendationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a recommendation for an unused permissions finding.
    /// </remarks>
    public Task<string> GenerateFindingRecommendation(GenerateFindingRecommendationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recommendation/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("analyzerArn", request.AnalyzerArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            GenerateFindingRecommendationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate Finding Recommendation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="GenerateFindingRecommendationError"/> instance.</returns>
    /// <remarks>
    /// Creates a recommendation for an unused permissions finding.
    /// </remarks>
    public Task<ApiResult<string, GenerateFindingRecommendationError>> GenerateFindingRecommendationAsResult(GenerateFindingRecommendationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recommendation/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("analyzerArn", request.AnalyzerArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            GenerateFindingRecommendationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Finding Recommendation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFindingRecommendationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFindingRecommendationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a finding recommendation for the specified analyzer.
    /// </remarks>
    public Task<GetFindingRecommendationResponse> GetFindingRecommendation(GetFindingRecommendationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recommendation/{id}"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("analyzerArn", request.AnalyzerArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFindingRecommendationResponse>(),
            GetFindingRecommendationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Finding Recommendation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetFindingRecommendationResponse"/> of <see cref="GetFindingRecommendationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a finding recommendation for the specified analyzer.
    /// </remarks>
    public Task<ApiResult<GetFindingRecommendationResponse, GetFindingRecommendationError>> GetFindingRecommendationAsResult(GetFindingRecommendationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recommendation/{id}"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("analyzerArn", request.AnalyzerArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFindingRecommendationResponse>(),
            GetFindingRecommendationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Finding V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFindingV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFindingV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about the specified finding. GetFinding and GetFindingV2 both use access-analyzer:GetFinding in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:GetFinding action.
    /// </remarks>
    public Task<GetFindingV2Response> GetFindingV2(GetFindingV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/findingv2/{id}"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("analyzerArn", request.AnalyzerArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFindingV2Response>(),
            GetFindingV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Finding V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetFindingV2Response"/> of <see cref="GetFindingV2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about the specified finding. GetFinding and GetFindingV2 both use access-analyzer:GetFinding in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:GetFinding action.
    /// </remarks>
    public Task<ApiResult<GetFindingV2Response, GetFindingV2Error>> GetFindingV2AsResult(GetFindingV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/findingv2/{id}"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("analyzerArn", request.AnalyzerArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFindingV2Response>(),
            GetFindingV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Findings V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFindingsV2Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFindingsV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of findings generated by the specified analyzer. ListFindings and ListFindingsV2 both use access-analyzer:ListFindings in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:ListFindings action. To learn about filter keys that you can use to retrieve a list of findings, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<ListFindingsV2Response> ListFindingsV2(ListFindingsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/findingv2"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListFindingsV2Response>(),
            ListFindingsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Findings V2
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListFindingsV2Response"/> of <see cref="ListFindingsV2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of findings generated by the specified analyzer. ListFindings and ListFindingsV2 both use access-analyzer:ListFindings in the Action element of an IAM policy statement. You must have permission to perform the access-analyzer:ListFindings action. To learn about filter keys that you can use to retrieve a list of findings, see IAM Access Analyzer filter keys in the IAM User Guide.
    /// </remarks>
    public Task<ApiResult<ListFindingsV2Response, ListFindingsV2Error>> ListFindingsV2AsResult(ListFindingsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/findingv2"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListFindingsV2Response>(),
            ListFindingsV2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
