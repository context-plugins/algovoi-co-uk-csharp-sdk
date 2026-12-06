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
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Requests.Mpp;

namespace AlgovoiCoUk.Api;

public sealed class Mpp
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Mpp(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Mpp Probe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMppProbeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discovery probe + operator-level paid resource.
    /// <para>
    /// No Authorization header → 402 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → verify on-chain → 200 receipt.
    /// </para>
    /// <para>
    /// Payment goes to the AlgoVoi operator address (not a tenant). No DB
    /// session needed — facilitator verifies on-chain; receipt is logged.
    /// </para>
    /// </remarks>
    public Task<JsonElement> DeleteMppProbe(DeleteMppProbeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/probe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            DeleteMppProbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Subscription Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMppSubByResourceIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// MPP subscription gate (API key auth).
    /// <para>
    /// No proof → 402 + intent="subscription" challenge with periodCount/periodUnit.
    /// Credential present → verify authority tx → create MppSubscription → return subscriptionId.
    /// </para>
    /// </remarks>
    public Task<JsonElement> GetMppSubByResourceId(GetMppSubByResourceIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/sub/{resource_id}"),
            [new TemplateParam("resource_id", request.ResourceId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-tenant-id", request.XTenantId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            GetMppSubByResourceIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Probe
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HeadMppProbeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discovery probe + operator-level paid resource.
    /// <para>
    /// No Authorization header → 402 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → verify on-chain → 200 receipt.
    /// </para>
    /// <para>
    /// Payment goes to the AlgoVoi operator address (not a tenant). No DB
    /// session needed — facilitator verifies on-chain; receipt is logged.
    /// </para>
    /// </remarks>
    public Task HeadMppProbe(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/probe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Head,
            EmptyBody.Instance,
            VoidResponse.Instance,
            HeadMppProbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Challenge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MppChallengeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MppChallengeMppChallengePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Explicit challenge pre-fetch for MPP agents that want to obtain a
    /// challenge token before building their payment transaction.
    /// <para>
    /// Returns the same challenge object that GET /mpp/{resource_id} returns
    /// in its 401 body, allowing agents to pipeline challenge fetch → pay →
    /// proof submission without the round-trip to the resource endpoint.
    /// </para>
    /// </remarks>
    public Task<MppChallengeResponse> MppChallengeMppChallengePost(MppChallengeMppChallengePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/challenge"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MppChallengeResponse>(),
            MppChallengeMppChallengePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Probe
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MppProbeMppProbeDeleteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discovery probe + operator-level paid resource.
    /// <para>
    /// No Authorization header → 402 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → verify on-chain → 200 receipt.
    /// </para>
    /// <para>
    /// Payment goes to the AlgoVoi operator address (not a tenant). No DB
    /// session needed — facilitator verifies on-chain; receipt is logged.
    /// </para>
    /// </remarks>
    public Task<JsonElement> MppProbeMppProbeDelete(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/probe"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            MppProbeMppProbeDeleteError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MppResourceMppResourceIdGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// IETF draft-httpauth-payment resource gate.
    /// <para>
    /// No Authorization header → HTTP 401 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → validate challenge echo → verify on-chain → HTTP 200.
    /// </para>
    /// <para>
    /// The x402 /protected/{resource_id} endpoint is completely unchanged.
    /// </para>
    /// </remarks>
    public Task<JsonElement> MppResourceMppResourceIdGet(MppResourceMppResourceIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/{resource_id}"),
            [new TemplateParam("resource_id", request.ResourceId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("x-tenant-id", request.XTenantId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            MppResourceMppResourceIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Subscription Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MppSubscriptionResourceMppSubResourceIdPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// MPP subscription gate (API key auth).
    /// <para>
    /// No proof → 402 + intent="subscription" challenge with periodCount/periodUnit.
    /// Credential present → verify authority tx → create MppSubscription → return subscriptionId.
    /// </para>
    /// </remarks>
    public Task<JsonElement> MppSubscriptionResourceMppSubResourceIdPost(MppSubscriptionResourceMppSubResourceIdPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/sub/{resource_id}"),
            [new TemplateParam("resource_id", request.ResourceId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-tenant-id", request.XTenantId),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            MppSubscriptionResourceMppSubResourceIdPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Verify Receipt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MppVerifyReceiptMppVerifyReceiptPostError"/> when the server returns an error response.</exception>
    public Task<JsonElement> MppVerifyReceiptMppVerifyReceiptPost(MppVerifyReceiptMppVerifyReceiptPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/verify/receipt"),
            [],
            [],
            [
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            MppVerifyReceiptMppVerifyReceiptPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Verify Rfc9421
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MppVerifyRfc9421MppVerifyRfc9421PostError"/> when the server returns an error response.</exception>
    public Task<JsonElement> MppVerifyRfc9421MppVerifyRfc9421Post(MppVerifyRfc9421MppVerifyRfc9421PostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/verify/rfc9421"),
            [],
            [],
            [
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            MppVerifyRfc9421MppVerifyRfc9421PostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Probe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OptionsMppProbeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discovery probe + operator-level paid resource.
    /// <para>
    /// No Authorization header → 402 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → verify on-chain → 200 receipt.
    /// </para>
    /// <para>
    /// Payment goes to the AlgoVoi operator address (not a tenant). No DB
    /// session needed — facilitator verifies on-chain; receipt is logged.
    /// </para>
    /// </remarks>
    public Task<JsonElement> OptionsMppProbe(OptionsMppProbeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/probe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Options,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            OptionsMppProbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Probe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchMppProbeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discovery probe + operator-level paid resource.
    /// <para>
    /// No Authorization header → 402 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → verify on-chain → 200 receipt.
    /// </para>
    /// <para>
    /// Payment goes to the AlgoVoi operator address (not a tenant). No DB
    /// session needed — facilitator verifies on-chain; receipt is logged.
    /// </para>
    /// </remarks>
    public Task<JsonElement> PatchMppProbe(PatchMppProbeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/probe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            PatchMppProbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Probe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostMppProbeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discovery probe + operator-level paid resource.
    /// <para>
    /// No Authorization header → 402 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → verify on-chain → 200 receipt.
    /// </para>
    /// <para>
    /// Payment goes to the AlgoVoi operator address (not a tenant). No DB
    /// session needed — facilitator verifies on-chain; receipt is logged.
    /// </para>
    /// </remarks>
    public Task<JsonElement> PostMppProbe(PostMppProbeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/probe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            PostMppProbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mpp Probe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutMppProbeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discovery probe + operator-level paid resource.
    /// <para>
    /// No Authorization header → 402 + WWW-Authenticate: Payment challenge.
    /// Authorization: Payment → verify on-chain → 200 receipt.
    /// </para>
    /// <para>
    /// Payment goes to the AlgoVoi operator address (not a tenant). No DB
    /// session needed — facilitator verifies on-chain; receipt is logged.
    /// </para>
    /// </remarks>
    public Task<JsonElement> PutMppProbe(PutMppProbeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mpp/probe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            PutMppProbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
