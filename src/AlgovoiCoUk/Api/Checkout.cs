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
using AlgovoiCoUk.Requests.Checkout;

namespace AlgovoiCoUk.Api;

public sealed class Checkout
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Checkout(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Abandon Checkout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AbandonCheckoutCheckoutTokenAbandonPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Customer-initiated checkout abandonment.
    /// <para>
    /// No <c>cancel_secret</c> required: anyone who has the checkout URL can already
    /// walk away from their own checkout. This endpoint just makes the
    /// abandonment EXPLICIT to the platform — without it, the merchant order
    /// stays in <c>Pending</c> indefinitely, and OpenCart's <c>algovoi.callback</c>
    /// polling our <c>/status</c> would still see <c>active</c>, leading to confusing
    /// UX where a cancelled checkout returns to the merchant's checkout page
    /// instead of the merchant's "order cancelled" page.
    /// </para>
    /// <para>
    /// Only <c>active</c> links can be abandoned:
    /// * <c>paid</c> → 409 Conflict (let the JS show "Payment confirmed" instead)
    /// * <c>cancelled</c>→ 200 (idempotent — already cancelled)
    /// * <c>expired</c> → 410 Gone
    /// </para>
    /// <para>
    /// On success: marks <c>link.status = 'cancelled'</c> AND notifies the merchant
    /// platform (OpenCart etc.) to mark the order as Cancelled on their side.
    /// Always returns the redirect_url so the JS can wire the "Return to store"
    /// link target.
    /// </para>
    /// </remarks>
    public Task<JsonElement> AbandonCheckoutCheckoutTokenAbandonPost(AbandonCheckoutCheckoutTokenAbandonPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/abandon"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            AbandonCheckoutCheckoutTokenAbandonPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Checkout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelCheckoutCheckoutTokenCancelPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancel an active checkout link. Sets status to 'cancelled'.
    /// <para>
    /// F5 security fix: requires cancel_secret in the request body. The secret
    /// is generated at link-creation time and returned to the merchant only —
    /// it is never embedded in the public checkout page. This prevents an
    /// attacker who merely knows the checkout URL from cancelling the link.
    /// </para>
    /// <para>
    /// Only active links can be cancelled. Paid/expired/already-cancelled links
    /// return 409/410. Returns redirect_url so callers can redirect customers.
    /// </para>
    /// </remarks>
    public Task<JsonElement> CancelCheckoutCheckoutTokenCancelPost(CancelCheckoutCheckoutTokenCancelPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/cancel"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            CancelCheckoutCheckoutTokenCancelPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Checkout Build Txn
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckoutBuildTxnCheckoutTokenBuildTxnGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Build an unsigned Algorand/VOI transaction for WalletConnect signing.
    /// Caller supplies ?sender=. Returns {unsigned_txn: } ready
    /// to pass straight to algo_signTxn — no algosdk needed in the browser.
    /// </remarks>
    public Task<JsonElement> CheckoutBuildTxnCheckoutTokenBuildTxnGet(CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/build-txn"),
            [new TemplateParam("token", request.Token)],
            [new Param("sender", request.Sender)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            CheckoutBuildTxnCheckoutTokenBuildTxnGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Checkout Qr
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckoutQrCheckoutTokenQrGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generate a QR code PNG for any short string (used for WalletConnect pairing URIs).
    /// Returns image/png so the browser can use it as without any JS QR library.
    /// </remarks>
    public Task<JsonElement> CheckoutQrCheckoutTokenQrGet(CheckoutQrCheckoutTokenQrGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/qr"),
            [new TemplateParam("token", request.Token)],
            [new Param("data", request.Data)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            CheckoutQrCheckoutTokenQrGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Checkout Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckoutStatusCheckoutTokenStatusGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Polling endpoint — returns whether the link has been paid.
    /// <para>
    /// Safe to call repeatedly; does not mutate state.
    /// Returns { "status": "active"|"paid"|"expired"|"cancelled", "redirect_url": str|null }
    /// </para>
    /// </remarks>
    public Task<JsonElement> CheckoutStatusCheckoutTokenStatusGet(CheckoutStatusCheckoutTokenStatusGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/status"),
            [new TemplateParam("token", request.Token)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            CheckoutStatusCheckoutTokenStatusGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Checkout Submit Txn
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accept a base64-encoded signed Algorand/VOI transaction, submit it to algod,
    /// and return the tx_id for verification via the existing /verify endpoint.
    /// </remarks>
    public Task<JsonElement> CheckoutSubmitTxnCheckoutTokenSubmitTxnPost(CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/submit-txn"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detect Payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DetectPaymentCheckoutTokenDetectGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Auto-detect inbound payment by polling the chain's indexer/mirror node.
    /// <para>
    /// Supports all chains:
    /// - Algorand/VOI: queries indexer /v2/transactions?address=...¬e-prefix=...
    /// - Hedera: queries Mirror Node /api/v1/transactions?account.id=...
    /// </para>
    /// <para>
    /// Returns {"found": true, "tx_id": "..."} when detected, or {"found": false}.
    /// </para>
    /// </remarks>
    public Task<JsonElement> DetectPaymentCheckoutTokenDetectGet(DetectPaymentCheckoutTokenDetectGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/detect"),
            [new TemplateParam("token", request.Token)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            DetectPaymentCheckoutTokenDetectGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit Sponsored
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitSponsoredCheckoutTokenSubmitSponsoredPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accept a customer's signed 0-fee transaction and submit it via the
    /// tenant's sponsor wallet (atomic group fee pooling).
    /// <para>
    /// Body: { "signed_tx": base64, "chain": "algorand-mainnet" | "voi-mainnet" }
    /// </para>
    /// <para>
    /// If the tenant has no sponsor wallet configured, returns
    /// {"error": "not_sponsored", "fallback": true} so the client can fall back
    /// to normal payment flow.
    /// </para>
    /// </remarks>
    public Task<JsonElement> SubmitSponsoredCheckoutTokenSubmitSponsoredPost(SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/submit-sponsored"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            SubmitSponsoredCheckoutTokenSubmitSponsoredPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify Checkout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CheckoutVerifyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifyCheckoutCheckoutTokenVerifyPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify the payer's on-chain transaction and mark the payment link paid.
    /// <para>
    /// The payer must have sent exactly the required amount to the receiver address
    /// on the correct chain. The facilitator performs the on-chain verification.
    /// </para>
    /// <para>
    /// Returns the redirect_url on success so the browser JS can redirect.
    /// Returns 422 if the transaction is invalid or cannot be verified.
    /// Returns 409 if the link is already paid.
    /// Returns 410 if the link is expired or cancelled.
    /// </para>
    /// </remarks>
    public Task<CheckoutVerifyResponse> VerifyCheckoutCheckoutTokenVerifyPost(VerifyCheckoutCheckoutTokenVerifyPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/verify"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckoutVerifyResponse>(),
            VerifyCheckoutCheckoutTokenVerifyPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Bridge Info
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return all EVM chains Allbridge supports as bridge SOURCES for the
    /// tenant's configured destination chain (Algorand USDCa or Solana USDC),
    /// pre-computed with the exact send amount (checkout amount + bridge fee).
    /// <para>
    /// Also returns the destination metadata so the frontend can render the
    /// right "USDC on " label without a second round-trip.
    /// </para>
    /// </remarks>
    public Task<JsonElement> XchainBridgeInfoCheckoutTokenXchainBridgeInfoGet(XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/bridge-info"),
            [new TemplateParam("token", request.Token)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Bridge Send
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainBridgeSendCheckoutTokenXchainBridgeSendPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Build the swapAndBridge calldata server-side and return it for MetaMask to sign.
    /// <para>
    /// Body schema:
    /// Required: evm_address, chain_id, usdc_address, bridge_amount
    /// One of: algo_address (legacy field name, used for Algorand destination)
    /// recipient_address (preferred — works for any destination)
    /// </para>
    /// <para>
    /// Returns: { to, data, value } — pass directly to eth_sendTransaction.
    /// </para>
    /// <para>
    /// The destination chain is taken from the tenant's xchain_destination_chain
    /// setting; the frontend doesn't pass it (and shouldn't be allowed to,
    /// because that would let a hostile shopper redirect bridge inflow to a
    /// different chain).
    /// </para>
    /// </remarks>
    public Task<JsonElement> XchainBridgeSendCheckoutTokenXchainBridgeSendPost(XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/bridge-send"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainBridgeSendCheckoutTokenXchainBridgeSendPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Bridge Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Poll Allbridge for cross-chain transfer completion + advance the
    /// bridge-attempt lifecycle.
    /// <para>
    /// Reads <c>tx_hash</c> as the SOURCE-chain tx (the one MetaMask returned).
    /// Looks up the persisted attempt by source_tx_hash, polls Allbridge,
    /// and on completion records the destination tx hash on the attempt
    /// row so the verifier can run against the SPECIFIC dest tx (not "any
    /// matching tx in window").
    /// </para>
    /// <para>
    /// Idempotent — repeated polls only update DB state on transitions.
    /// </para>
    /// </remarks>
    public Task<JsonElement> XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGet(XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/bridge-status/{tx_hash}"),
            [new TemplateParam("token", request.Token), new TemplateParam("tx_hash", request.TxHash)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Optin Submit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sign and submit the pending USDCa opt-in transaction.
    /// Body: { "evm_address": "0x...", "signature": "0x..." }
    /// Returns: { "optin_tx_id": "..." }
    /// </remarks>
    public Task<JsonElement> XchainOptinSubmitCheckoutTokenXchainOptinSubmitPost(XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/optin-submit"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Prepare
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainPrepareCheckoutTokenXchainPreparePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Derive the Algorand LogicSig address for an EVM wallet and check funding.
    /// If sufficiently funded, builds the unsigned payment tx ready for EIP-712 signing.
    /// Body: { "evm_address": "0x..." }
    /// </remarks>
    public Task<JsonElement> XchainPrepareCheckoutTokenXchainPreparePost(XchainPrepareCheckoutTokenXchainPreparePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/prepare"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainPrepareCheckoutTokenXchainPreparePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Prepare Optin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fund the LogicSig address from the platform sponsor wallet and build an
    /// unsigned USDCa opt-in transaction for EIP-712 signing.
    /// Body: { "evm_address": "0x..." }
    /// Returns: { "eip712_message": {...} }
    /// </remarks>
    public Task<JsonElement> XchainPrepareOptinCheckoutTokenXchainPrepareOptinPost(XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/prepare-optin"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Source Tx Recorded
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Called by the frontend immediately after MetaMask returns a tx hash for
    /// the swapAndBridge call. Records the source_tx_hash on the bridge-attempt
    /// row, advancing its state from <c>pending_signature</c> to <c>pending_bridge</c>.
    /// <para>
    /// Body: { attempt_id: int, source_tx_hash: str }
    /// </para>
    /// <para>
    /// Idempotent: re-POSTing with the same source_tx_hash for the same
    /// attempt is a no-op. Mismatched source_tx_hash on a row that already has
    /// one is rejected with 400 — exactly one source tx per attempt.
    /// </para>
    /// <para>
    /// Per Comet review 2026-05-04 — without this, AlgoVoi can't reconcile
    /// Allbridge's destination tx back to the shopper's checkout.
    /// </para>
    /// </remarks>
    public Task<JsonElement> XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPost(XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/source-tx-recorded"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Xchain Submit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="XchainSubmitCheckoutTokenXchainSubmitPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sign and submit the pending xChain transaction using the EVM wallet's EIP-712 signature.
    /// Body: { "evm_address": "0x...", "signature": "0x..." }
    /// Returns { "tx_id": "..." }
    /// </remarks>
    public Task<JsonElement> XchainSubmitCheckoutTokenXchainSubmitPost(XchainSubmitCheckoutTokenXchainSubmitPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/checkout/{token}/xchain/submit"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            XchainSubmitCheckoutTokenXchainSubmitPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
