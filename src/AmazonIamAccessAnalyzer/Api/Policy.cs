using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonIamAccessAnalyzer.Core;
using AmazonIamAccessAnalyzer.Core.Exceptions;
using AmazonIamAccessAnalyzer.Core.Models;
using AmazonIamAccessAnalyzer.Core.Request;
using AmazonIamAccessAnalyzer.Core.Response;
using AmazonIamAccessAnalyzer.Errors;
using AmazonIamAccessAnalyzer.Models;
using AmazonIamAccessAnalyzer.Requests.Policy;

namespace AmazonIamAccessAnalyzer.Api;

public sealed class Policy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Policy(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Policy Generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelPolicyGenerationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels the requested policy generation.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CancelPolicyGeneration(CancelPolicyGenerationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/generation/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelPolicyGenerationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Policy Generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="CancelPolicyGenerationError"/> instance.</returns>
    /// <remarks>
    /// Cancels the requested policy generation.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelPolicyGenerationError>> CancelPolicyGenerationAsResult(CancelPolicyGenerationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/generation/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelPolicyGenerationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check Access Not Granted
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CheckAccessNotGrantedResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckAccessNotGrantedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Checks whether the specified access isn't allowed by a policy.
    /// </remarks>
    public Task<CheckAccessNotGrantedResponse> CheckAccessNotGranted(CheckAccessNotGrantedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/check-access-not-granted"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckAccessNotGrantedResponse>(),
            CheckAccessNotGrantedError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check Access Not Granted
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CheckAccessNotGrantedResponse"/> of <see cref="CheckAccessNotGrantedError"/> instance.</returns>
    /// <remarks>
    /// Checks whether the specified access isn't allowed by a policy.
    /// </remarks>
    public Task<ApiResult<CheckAccessNotGrantedResponse, CheckAccessNotGrantedError>> CheckAccessNotGrantedAsResult(CheckAccessNotGrantedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/check-access-not-granted"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckAccessNotGrantedResponse>(),
            CheckAccessNotGrantedError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check No New Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CheckNoNewAccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckNoNewAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Checks whether new access is allowed for an updated policy when compared to the existing policy. You can find examples for reference policies and learn how to set up and run a custom policy check for new access in the IAM Access Analyzer custom policy checks samples repository on GitHub. The reference policies in this repository are meant to be passed to the existingPolicyDocument request parameter.
    /// </remarks>
    public Task<CheckNoNewAccessResponse> CheckNoNewAccess(CheckNoNewAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/check-no-new-access"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckNoNewAccessResponse>(),
            CheckNoNewAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check No New Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CheckNoNewAccessResponse"/> of <see cref="CheckNoNewAccessError"/> instance.</returns>
    /// <remarks>
    /// Checks whether new access is allowed for an updated policy when compared to the existing policy. You can find examples for reference policies and learn how to set up and run a custom policy check for new access in the IAM Access Analyzer custom policy checks samples repository on GitHub. The reference policies in this repository are meant to be passed to the existingPolicyDocument request parameter.
    /// </remarks>
    public Task<ApiResult<CheckNoNewAccessResponse, CheckNoNewAccessError>> CheckNoNewAccessAsResult(CheckNoNewAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/check-no-new-access"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckNoNewAccessResponse>(),
            CheckNoNewAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check No Public Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CheckNoPublicAccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckNoPublicAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Checks whether a resource policy can grant public access to the specified resource type.
    /// </remarks>
    public Task<CheckNoPublicAccessResponse> CheckNoPublicAccess(CheckNoPublicAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/check-no-public-access"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckNoPublicAccessResponse>(),
            CheckNoPublicAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check No Public Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CheckNoPublicAccessResponse"/> of <see cref="CheckNoPublicAccessError"/> instance.</returns>
    /// <remarks>
    /// Checks whether a resource policy can grant public access to the specified resource type.
    /// </remarks>
    public Task<ApiResult<CheckNoPublicAccessResponse, CheckNoPublicAccessError>> CheckNoPublicAccessAsResult(CheckNoPublicAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/check-no-public-access"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckNoPublicAccessResponse>(),
            CheckNoPublicAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Generated Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGeneratedPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGeneratedPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the policy that was generated using StartPolicyGeneration.
    /// </remarks>
    public Task<GetGeneratedPolicyResponse> GetGeneratedPolicy(GetGeneratedPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/generation/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [
                new Param("includeResourcePlaceholders", request.IncludeResourcePlaceholders),
                new Param("includeServiceLevelTemplate", request.IncludeServiceLevelTemplate),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGeneratedPolicyResponse>(),
            GetGeneratedPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Generated Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetGeneratedPolicyResponse"/> of <see cref="GetGeneratedPolicyError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the policy that was generated using StartPolicyGeneration.
    /// </remarks>
    public Task<ApiResult<GetGeneratedPolicyResponse, GetGeneratedPolicyError>> GetGeneratedPolicyAsResult(GetGeneratedPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/generation/{jobId}"),
            [new TemplateParam("jobId", request.JobId)],
            [
                new Param("includeResourcePlaceholders", request.IncludeResourcePlaceholders),
                new Param("includeServiceLevelTemplate", request.IncludeServiceLevelTemplate),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGeneratedPolicyResponse>(),
            GetGeneratedPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Generations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyGenerationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyGenerationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the policy generations requested in the last seven days.
    /// </remarks>
    public Task<ListPolicyGenerationsResponse> ListPolicyGenerations(ListPolicyGenerationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/generation"),
            [],
            [
                new Param("principalArn", request.PrincipalArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyGenerationsResponse>(),
            ListPolicyGenerationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Generations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPolicyGenerationsResponse"/> of <see cref="ListPolicyGenerationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the policy generations requested in the last seven days.
    /// </remarks>
    public Task<ApiResult<ListPolicyGenerationsResponse, ListPolicyGenerationsError>> ListPolicyGenerationsAsResult(ListPolicyGenerationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/generation"),
            [],
            [
                new Param("principalArn", request.PrincipalArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyGenerationsResponse>(),
            ListPolicyGenerationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Policy Generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartPolicyGenerationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartPolicyGenerationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the policy generation request.
    /// </remarks>
    public Task<StartPolicyGenerationResponse> StartPolicyGeneration(StartPolicyGenerationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/generation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartPolicyGenerationResponse>(),
            StartPolicyGenerationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Policy Generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartPolicyGenerationResponse"/> of <see cref="StartPolicyGenerationError"/> instance.</returns>
    /// <remarks>
    /// Starts the policy generation request.
    /// </remarks>
    public Task<ApiResult<StartPolicyGenerationResponse, StartPolicyGenerationError>> StartPolicyGenerationAsResult(StartPolicyGenerationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/generation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartPolicyGenerationResponse>(),
            StartPolicyGenerationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Validate Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ValidatePolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ValidatePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Requests the validation of a policy and returns a list of findings. The findings help you identify issues and provide actionable recommendations to resolve the issue and enable you to author functional policies that meet security best practices.
    /// </remarks>
    public Task<ValidatePolicyResponse> ValidatePolicy(ValidatePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policy/validation"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ValidatePolicyResponse>(),
            ValidatePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Validate Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ValidatePolicyResponse"/> of <see cref="ValidatePolicyError"/> instance.</returns>
    /// <remarks>
    /// Requests the validation of a policy and returns a list of findings. The findings help you identify issues and provide actionable recommendations to resolve the issue and enable you to author functional policies that meet security best practices.
    /// </remarks>
    public Task<ApiResult<ValidatePolicyResponse, ValidatePolicyError>> ValidatePolicyAsResult(ValidatePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policy/validation"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ValidatePolicyResponse>(),
            ValidatePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
