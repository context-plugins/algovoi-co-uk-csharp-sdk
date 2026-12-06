using System;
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
using AlgovoiCoUk.Requests.Compliance;

namespace AlgovoiCoUk.Api;

public sealed class Compliance
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Compliance(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Attestation
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the gateway's full compliance posture as a verifiable
    /// transparency surface. Free, no rate limit (cached server-side).
    /// </remarks>
    public Task<JsonElement> AttestationComplianceAttestationGet(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/compliance/attestation"),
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
    /// Fetch chain-evidence capture status (and bundle, when captured)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SettlementEvidenceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the settlement-evidence capture status for one of the calling tenant's settled payments, keyed on its content-addressed settled_payment_ref. When status is 'captured', includes chain_binding = {scheme, bundle_sha256, bundle} — an offline-verifiable avm-proofpack state-proof bundle. Only the owning tenant may fetch its evidence.
    /// </remarks>
    public Task<SettlementEvidenceResponse> GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGet(GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/receipt/settlement-evidence/{settled_payment_ref}"),
            [new TemplateParam("settled_payment_ref", request.SettledPaymentRef)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SettlementEvidenceResponse>(),
            GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Screen
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScreenResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ScreenComplianceScreenPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pre-payment recipient screen. Returns a SAMLA-compliant verdict.
    /// </remarks>
    public Task<ScreenResponse> ScreenComplianceScreenPost(ScreenComplianceScreenPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/compliance/screen"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScreenResponse>(),
            ScreenComplianceScreenPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trust Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TrustQueryComplianceTrustQueryPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Composite trust verdict over a chain of substrate receipts.
    /// <para>
    /// Submit decoded compliance receipts, settlement attestations, refund receipts,
    /// and/or cancellation receipts. Returns TRUSTED/PROVISIONAL/INSUFFICIENT_EVIDENCE/
    /// UNTRUSTED plus a content-addressed composite_hash and a signed CtqResponse.
    /// </para>
    /// </remarks>
    public Task<TrustQueryResponse> TrustQueryComplianceTrustQueryPost(TrustQueryComplianceTrustQueryPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/compliance/trust-query"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TrustQueryResponse>(),
            TrustQueryComplianceTrustQueryPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify a JWS compliance receipt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReceiptVerifyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifyReceiptV1ReceiptVerifyPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cryptographically verifies a compact JWS compliance receipt or settlement attestation. Checks signature, algorithm whitelist, canon_version registry, JCS re-canonicalisation, required fields, and optionally payment_hash binding.
    /// </remarks>
    public Task<ReceiptVerifyResponse> VerifyReceiptV1ReceiptVerifyPost(VerifyReceiptV1ReceiptVerifyPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/receipt/verify"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReceiptVerifyResponse>(),
            VerifyReceiptV1ReceiptVerifyPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
