using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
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
using AlgovoiCoUk.Requests.Verify;

namespace AlgovoiCoUk.Api;

public sealed class Verify
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Verify(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// action_ref verifier — schema and spec reference
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the input schema and spec reference for the action_ref verifier.
    /// </remarks>
    public Task<JsonElement> ActionRefInfoVerifyActionRefGet(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/verify/action-ref"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Explain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExplainVerifyRfc9421ExplainPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Debug a signed message: pass/fail PLUS why -- the exact canonical signing base, covered components,
    /// params, a Content-Digest recomputation, and human 'how to fix' notes. Free. This is the #1 thing agent
    /// builders asked us to ship. public_key_hex/did_key is optional; without it you still get the signing base.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ExplainVerifyRfc9421ExplainPost(ExplainVerifyRfc9421ExplainPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/verify/rfc9421/explain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ExplainVerifyRfc9421ExplainPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// MPP payment verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MppVerifyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MppVerifyV1VerifyPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify an on-chain payment transaction for the MPP adapter.
    /// <para>
    /// The adapter submits the tx_id and network from the payer's credential;
    /// the gateway looks up the resource definition to get the expected amount
    /// and receiver, then delegates to the facilitator for on-chain confirmation.
    /// </para>
    /// <para>
    /// Returns a receipt JWT on success.
    /// </para>
    /// </remarks>
    public Task<MppVerifyResponse> MppVerifyV1VerifyPost(MppVerifyV1VerifyPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/verify"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MppVerifyResponse>(),
            MppVerifyV1VerifyPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// RFC 9421 verifier — schema and spec reference
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the input schema and spec reference for the RFC 9421 verifier.
    /// </remarks>
    public Task<JsonElement> Rfc9421InfoVerifyRfc9421Get(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/verify/rfc9421"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sign Demo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SignDemoVerifyRfc9421SignPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Known-good signer/playground: give raw request inputs, get a correctly-signed request + the
    /// signing base + an EPHEMERAL demo key to verify it with. NEVER send a private key — it signs with a
    /// fresh throwaway key so you can diff your own signer against a reference. Free.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> SignDemoVerifyRfc9421SignPost(SignDemoVerifyRfc9421SignPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/verify/rfc9421/sign"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SignDemoVerifyRfc9421SignPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Compute and verify an action_ref canonical hash
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActionRefResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifyActionRefVerifyActionRefPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compute the canonical action_ref for the supplied payload.
    /// <para>
    /// The canonical form is RFC 8785 JCS (keys sorted, no whitespace).
    /// The action_ref is SHA-256(canonical_bytes), lowercase hex.
    /// </para>
    /// <para>
    /// This is the same computation the AlgoVoi production stack applies
    /// before issuing a compliance receipt — any implementation that
    /// produces a different hash for the same input is non-conformant.
    /// </para>
    /// </remarks>
    public Task<ActionRefResponse> VerifyActionRefVerifyActionRefPost(VerifyActionRefVerifyActionRefPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/verify/action-ref"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ActionRefResponse>(),
            VerifyActionRefVerifyActionRefPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify an audit bundle.
    /// <para>
    /// The request body MUST be JSON. The bundle is verified in-memory and the
    /// result is returned; nothing is persisted. If the bundle is signed and
    /// you want bundle_signature verified, pass the signing key in the
    /// <c>X-Audit-Bundle-Key</c> header; otherwise the signature step is skipped
    /// (the structural checks 1 and 2 still run).
    /// </para>
    /// </remarks>
    public Task<JsonElement> VerifyVerifyPost(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/verify"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifyVerifyRfc9421PostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify a signed message offline. Caller supplies the envelope + the key they
    /// EXPECT the signer to hold (anchoring). Returns valid/errors -- never throws on a
    /// verification failure, only on a malformed request.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> VerifyVerifyRfc9421Post(VerifyVerifyRfc9421PostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/verify/rfc9421"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            VerifyVerifyRfc9421PostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
