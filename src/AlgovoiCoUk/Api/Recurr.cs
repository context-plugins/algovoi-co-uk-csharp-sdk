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
using AlgovoiCoUk.Requests.Recurr;

namespace AlgovoiCoUk.Api;

public sealed class Recurr
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Recurr(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Challenge Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ChallengeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ChallengeEndpointV1RecurrAuthChallengePostError"/> when the server returns an error response.</exception>
    public Task<ChallengeResponse> ChallengeEndpointV1RecurrAuthChallengePost(ChallengeEndpointV1RecurrAuthChallengePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurr/auth/challenge"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ChallengeResponse>(),
            ChallengeEndpointV1RecurrAuthChallengePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// My Invoices
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SubscriptionInvoiceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MyInvoicesV1RecurrMeInvoicesGetError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<SubscriptionInvoiceResponse>> MyInvoicesV1RecurrMeInvoicesGet(MyInvoicesV1RecurrMeInvoicesGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurr/me/invoices"),
            [],
            [
                new Param("subscription_id", request.SubscriptionId),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SubscriptionInvoiceResponse>>(),
            MyInvoicesV1RecurrMeInvoicesGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// My Subscription Cancel
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPost(MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurr/me/subscriptions/{subscription_id}/cancel"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [],
            [
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SubscriptionResponse>(),
            MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// My Subscription Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError"/> when the server returns an error response.</exception>
    public Task<SubscriptionResponse> MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGet(MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurr/me/subscriptions/{subscription_id}"),
            [new TemplateParam("subscription_id", request.SubscriptionId)],
            [],
            [new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SubscriptionResponse>(),
            MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// My Subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MySubscriptionsV1RecurrMeSubscriptionsGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cross-tenant. Returns every subscription where the wallet matches a
    /// customer row, regardless of which tenant owns that subscription.
    /// </remarks>
    public Task<IReadOnlyList<SubscriptionResponse>> MySubscriptionsV1RecurrMeSubscriptionsGet(MySubscriptionsV1RecurrMeSubscriptionsGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurr/me/subscriptions"),
            [],
            [
                new Param("status", request.Status),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SubscriptionResponse>>(),
            MySubscriptionsV1RecurrMeSubscriptionsGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifyEndpointV1RecurrAuthVerifyPostError"/> when the server returns an error response.</exception>
    public Task<VerifyResponse> VerifyEndpointV1RecurrAuthVerifyPost(VerifyEndpointV1RecurrAuthVerifyPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurr/auth/verify"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<VerifyResponse>(),
            VerifyEndpointV1RecurrAuthVerifyPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
