using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AlgovoiCoUk.Core;
using AlgovoiCoUk.Core.Authentication;
using AlgovoiCoUk.Core.Exceptions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Request;
using AlgovoiCoUk.Core.Response;
using AlgovoiCoUk.Errors;
using AlgovoiCoUk.Requests.SuiteStore;

namespace AlgovoiCoUk.Api;

public sealed class SuiteStore
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SuiteStore(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Suite Store Activate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SuiteStoreActivateSuiteStoreOrderTokenActivatePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Bind a paid Agent Mesh entitlement to its holder's agent DIDs and mint the licence.
    /// <para>
    /// The mesh settles only for a PARTY to a transaction, so the licence must name its holder. We
    /// cannot know that at checkout, hence this step.
    /// </para>
    /// <para>
    /// Binding is near-permanent by design. Same DIDs =&gt; idempotent (re-fetch your licence). Different
    /// DIDs =&gt; a rebind, allowed only once every REBIND_COOLDOWN (see the constant): rare enough that no
    /// one can rebind per-counterparty to run a rail, frequent enough to rescue a lost key. A rebind
    /// re-mints the licence bound to the new DIDs under a fresh fulfilment ref and supersedes the old
    /// one in our records. The old licence is offline-verifiable, so this cannot claw back a *stolen*
    /// key already in another party's hands — it restores control after a genuine loss.
    /// </para>
    /// <para>
    /// The read-then-write runs under SELECT … FOR UPDATE. Without that row lock two concurrent
    /// activations could both observe "not yet bound" and both mint, quietly defeating the whole
    /// control (a TOCTOU race). The lock is load-bearing security, not an optimisation.
    /// </para>
    /// </remarks>
    public Task<JsonElement> SuiteStoreActivateSuiteStoreOrderTokenActivatePost(SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/suite-store/order/{token}/activate"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            SuiteStoreActivateSuiteStoreOrderTokenActivatePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Suite Store Checkout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SuiteStoreCheckoutSuiteStoreCheckoutPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a hosted-checkout payment link + a pending order keyed by the link token.
    /// </remarks>
    public Task<JsonElement> SuiteStoreCheckoutSuiteStoreCheckoutPost(SuiteStoreCheckoutSuiteStoreCheckoutPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/suite-store/checkout"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            SuiteStoreCheckoutSuiteStoreCheckoutPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Suite Store Order Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError"/> when the server returns an error response.</exception>
    public Task<JsonElement> SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGet(SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/suite-store/order/{token}/status"),
            [new TemplateParam("token", request.Token)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Suite Store Settled
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SuiteStoreSettledSuiteStoreSettledPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Inbound settlement webhook. Verify HMAC → fulfil → cache + email. Idempotent.
    /// <para>
    /// Returns 200 once fulfilled (or already fulfilled / not-a-suite-order); 5xx on fulfilment failure
    /// so the outbound dispatcher redelivers with backoff.
    /// </para>
    /// </remarks>
    public Task<JsonElement> SuiteStoreSettledSuiteStoreSettledPost(SuiteStoreSettledSuiteStoreSettledPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/suite-store/settled"),
            [],
            [],
            [
                new HeaderParam("x-algovoi-signature", request.XAlgovoiSignature),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            SuiteStoreSettledSuiteStoreSettledPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
