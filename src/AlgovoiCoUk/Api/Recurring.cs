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
using AlgovoiCoUk.Requests.Recurring;

namespace AlgovoiCoUk.Api;

public sealed class Recurring
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Recurring(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Confirm Authority Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Mark an authority active after on-chain landing.
    /// <para>
    /// The tenant calls this once they (or the AlgoVoi widget) has confirmed
    /// the customer's signed transaction group landed on-chain. ``on_chain_address``
    /// carries the chain-specific identifier (e.g. ``app:``).
    /// </para>
    /// </remarks>
    public Task<AuthorityResponse> ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPost(ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/authorities/{authority_id}/confirm"),
            [new TemplateParam("authority_id", request.AuthorityId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorityResponse>(),
            ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Authority Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorityCreateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAuthorityEndpointV1RecurringAuthoritiesPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Tier 2 standing authority for an existing subscription.
    /// <para>
    /// Returns the server-recorded authority (status='pending') plus the
    /// chain-specific payload the customer's wallet signs to land the
    /// on-chain authorisation. The AlgoVoi widget consumes the payload;
    /// the customer signs the 6-action atomic group; AlgoVoi confirms the
    /// landing and a separate POST /confirm transitions to 'active'.
    /// </para>
    /// </remarks>
    public Task<AuthorityCreateResponse> CreateAuthorityEndpointV1RecurringAuthoritiesPost(CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/authorities"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorityCreateResponse>(),
            CreateAuthorityEndpointV1RecurringAuthoritiesPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Authority Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError"/> when the server returns an error response.</exception>
    public Task<AuthorityResponse> GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGet(GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/authorities/{authority_id}"),
            [new TemplateParam("authority_id", request.AuthorityId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AuthorityResponse>(),
            GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Authorities Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="AuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAuthoritiesEndpointV1RecurringAuthoritiesGetError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<AuthorityResponse>> ListAuthoritiesEndpointV1RecurringAuthoritiesGet(ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/authorities"),
            [],
            [
                new Param("subscription_id", request.SubscriptionId),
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
            JsonResponse.Create<IReadOnlyList<AuthorityResponse>>(),
            ListAuthoritiesEndpointV1RecurringAuthoritiesGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Manual Pull Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ManualPullEndpointV1RecurringPullsPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Manually request a pull cycle. Returns the (unchanged) authority record.
    /// <para>
    /// The actual chain-side pull submission is performed by the Sprint 1.5c
    /// cycle reaper (which this endpoint signals via setting
    /// ``next_cycle_due_at = now``). For 1.5b this endpoint validates the
    /// request shape and updates next_cycle_due_at; the reaper picks up
    /// on its next sweep.
    /// </para>
    /// <para>
    /// 202 Accepted — the pull will execute on the reaper's next tick, not
    /// synchronously.
    /// </para>
    /// </remarks>
    public Task<AuthorityResponse> ManualPullEndpointV1RecurringPullsPost(ManualPullEndpointV1RecurringPullsPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/pulls"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorityResponse>(),
            ManualPullEndpointV1RecurringPullsPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Authority Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError"/> when the server returns an error response.</exception>
    public Task<AuthorityResponse> PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePost(PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/authorities/{authority_id}/pause"),
            [new TemplateParam("authority_id", request.AuthorityId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AuthorityResponse>(),
            PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Authority Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError"/> when the server returns an error response.</exception>
    public Task<AuthorityResponse> ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePost(ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/authorities/{authority_id}/resume"),
            [new TemplateParam("authority_id", request.AuthorityId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorityResponse>(),
            ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Authority Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError"/> when the server returns an error response.</exception>
    public Task<AuthorityResponse> RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePost(RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/authorities/{authority_id}/revoke"),
            [new TemplateParam("authority_id", request.AuthorityId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AuthorityResponse>(),
            RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
