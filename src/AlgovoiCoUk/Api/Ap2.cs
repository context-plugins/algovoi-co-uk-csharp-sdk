using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AlgovoiCoUk.Core;
using AlgovoiCoUk.Core.Authentication;
using AlgovoiCoUk.Core.ErrorResponse;
using AlgovoiCoUk.Core.Exceptions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Request;
using AlgovoiCoUk.Core.Response;
using AlgovoiCoUk.Errors;
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Requests.Ap2;

namespace AlgovoiCoUk.Api;

public sealed class Ap2
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Ap2(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// AP2 mandate verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ap2VerifyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="Ap2VerifyV1Ap2VerifyPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify an AP2 mandate credential submitted by a payer.
    /// <para>
    /// The mandate dict must contain a ``signature`` field holding the JWT
    /// access token issued by POST /ap2/confirm. The gateway verifies the
    /// JWT signature, checks that the tenant_id claim matches the authenticated
    /// tenant, and confirms the token has not expired.
    /// </para>
    /// <para>
    /// Returns ``{"verified": true}`` on success.
    /// </para>
    /// </remarks>
    public Task<Ap2VerifyResponse> Ap2VerifyV1Ap2VerifyPost(Ap2VerifyV1Ap2VerifyPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/ap2/verify"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ap2VerifyResponse>(),
            Ap2VerifyV1Ap2VerifyPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Confirm on-chain transaction; gateway verifies via facilitator and issues JWT
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ap2ConfirmResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfirmPaymentAp2ConfirmPostError"/> when the server returns an error response.</exception>
    public Task<Ap2ConfirmResponse> ConfirmPaymentAp2ConfirmPost(ConfirmPaymentAp2ConfirmPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ap2/confirm"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ap2ConfirmResponse>(),
            ConfirmPaymentAp2ConfirmPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Inspect AP2 mandate chain state by cart_id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ap2StatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStatusAp2StatusCartIdGetError"/> when the server returns an error response.</exception>
    public Task<Ap2StatusResponse> GetStatusAp2StatusCartIdGet(GetStatusAp2StatusCartIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ap2/status/{cart_id}"),
            [new TemplateParam("cart_id", request.CartId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Ap2StatusResponse>(),
            GetStatusAp2StatusCartIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit PaymentMandate; verify user_authorization and return crypto challenge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ap2PayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InitiatePaymentAp2PayPostError"/> when the server returns an error response.</exception>
    public Task<Ap2PayResponse> InitiatePaymentAp2PayPost(InitiatePaymentAp2PayPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ap2/pay"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ap2PayResponse>(),
            InitiatePaymentAp2PayPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AP2 extensions supported by this gateway
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ap2ExtensionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the AP2 extensions this gateway supports. Used by AP2 agents to
    /// discover available payment methods (e.g. AlgoVoi crypto rails) before
    /// constructing a CartMandate.
    /// </remarks>
    public Task<Ap2ExtensionsResponse> ListExtensionsAp2ExtensionsGet(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ap2/extensions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Ap2ExtensionsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit a merchant-signed CartMandate, verified against an accepted IntentMandate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ap2CartResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitCartAp2CartPostError"/> when the server returns an error response.</exception>
    public Task<Ap2CartResponse> SubmitCartAp2CartPost(SubmitCartAp2CartPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ap2/cart"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ap2CartResponse>(),
            SubmitCartAp2CartPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit an IntentMandate to open an AP2 shopping session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ap2IntentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitIntentAp2IntentPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Receive an IntentMandate. If user_authorization is present (SD-JWT-VC),
    /// verification is deferred to /pay where it binds to specific cart and
    /// payment hashes — at /intent stage we have nothing concrete to bind to.
    /// <para>
    /// Per spec: if intent is not user-signed, user_cart_confirmation_required
    /// MUST be True (otherwise the agent could shop unilaterally without consent).
    /// </para>
    /// </remarks>
    public Task<Ap2IntentResponse> SubmitIntentAp2IntentPost(SubmitIntentAp2IntentPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ap2/intent"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ap2IntentResponse>(),
            SubmitIntentAp2IntentPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
