using System;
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
using AlgovoiCoUk.Requests.RecurrPublic;

namespace AlgovoiCoUk.Api;

public sealed class RecurrPublic
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal RecurrPublic(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Portal Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PortalPageRecurrPortalGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Tenant-agnostic customer portal — connect wallet, see all subscriptions
    /// across every merchant who has billed that wallet.
    /// <para>
    /// Embeds zero JS framework. Wallets:
    /// - EVM (Base, Tempo, ...): MetaMask injected provider + EIP-191 personal_sign
    /// - Solana: window.solana (Phantom)
    /// - Algorand / VOI: Pera, Defly, Lute (signData with "MX" prefix)
    /// - Stellar: Stellar Wallets Kit (Freighter, Albedo, xBull, Lobstr, Hana, Rabet)
    /// - Hedera: Hedera Wallet Connect (HashPack, Blade, Kabila) via Reown
    /// </para>
    /// <para>
    /// Security: pre-sale Comet third-pass review (2026-05-07, Task A) caught
    /// that the previous <c>replace('"', "")</c> sanitisation of the <c>chain</c> query
    /// parameter was insufficient — single quotes and semicolons fell through
    /// into a JS string literal under the legacy 'unsafe-inline' CSP applied
    /// to /recurr/portal, enabling reflected XSS via <c>?chain='; alert(1);//</c>.
    /// Replaced with a strict allowlist. The <c>wc_pid</c> reflection is also
    /// tightened to a 32-char-hex regex even though it sources from settings.
    /// </para>
    /// </remarks>
    public Task<string> PortalPageRecurrPortalGet(PortalPageRecurrPortalGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recurr/portal"),
            [],
            [new Param("chain", request.Chain)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            PlainTextResponse.CreateString(),
            PortalPageRecurrPortalGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Public Cancel Commit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublicCancelCommitRecurrCancelCancelSecretPostError"/> when the server returns an error response.</exception>
    public Task<string> PublicCancelCommitRecurrCancelCancelSecretPost(PublicCancelCommitRecurrCancelCancelSecretPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recurr/cancel/{cancel_secret}"),
            [new TemplateParam("cancel_secret", request.CancelSecret)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            PlainTextResponse.CreateString(),
            PublicCancelCommitRecurrCancelCancelSecretPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Public Cancel Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublicCancelPageRecurrCancelCancelSecretGetError"/> when the server returns an error response.</exception>
    public Task<string> PublicCancelPageRecurrCancelCancelSecretGet(PublicCancelPageRecurrCancelCancelSecretGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recurr/cancel/{cancel_secret}"),
            [new TemplateParam("cancel_secret", request.CancelSecret)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            PlainTextResponse.CreateString(),
            PublicCancelPageRecurrCancelCancelSecretGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
