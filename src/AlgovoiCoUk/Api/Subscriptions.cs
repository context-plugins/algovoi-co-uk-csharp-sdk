using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AlgovoiCoUk.Core;
using AlgovoiCoUk.Core.Authentication;
using AlgovoiCoUk.Core.Exceptions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Request;
using AlgovoiCoUk.Core.Response;
using AlgovoiCoUk.Errors;
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Requests.Subscriptions;

namespace AlgovoiCoUk.Api;

public sealed class Subscriptions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Subscriptions(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Cancel Subscription Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPost(CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions/{subscription_id}/cancel"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubscriptionResponse>(),
            CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Subscription Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSubscriptionEndpointV1SubscriptionsPostError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> CreateSubscriptionEndpointV1SubscriptionsPost(CreateSubscriptionEndpointV1SubscriptionsPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubscriptionResponse>(),
            CreateSubscriptionEndpointV1SubscriptionsPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGet(GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions/{subscription_id}"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SubscriptionResponse>(),
            GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscription Invoices Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SubscriptionInvoiceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<SubscriptionInvoiceResponse>> ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGet(ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions/{subscription_id}/invoices"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("tenant_id", request.TenantId),
            ],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SubscriptionInvoiceResponse>>(),
            ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscriptions Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionsEndpointV1SubscriptionsGetError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<SubscriptionResponse>> ListSubscriptionsEndpointV1SubscriptionsGet(ListSubscriptionsEndpointV1SubscriptionsGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions"),
            [],
            [
                new Param("status", request.Status),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("tenant_id", request.TenantId),
            ],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SubscriptionResponse>>(),
            ListSubscriptionsEndpointV1SubscriptionsGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Subscription Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePost(PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions/{subscription_id}/pause"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SubscriptionResponse>(),
            PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Subscription Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePost(ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions/{subscription_id}/resume"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SubscriptionResponse>(),
            ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Subscription Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatch(UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/subscriptions/{subscription_id}"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubscriptionResponse>(),
            UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
