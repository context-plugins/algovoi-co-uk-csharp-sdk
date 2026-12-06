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
using AlgovoiCoUk.Requests.RecurringHostedAuth;

namespace AlgovoiCoUk.Api;

public sealed class RecurringHostedAuth
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal RecurringHostedAuth(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Confirm hosted-auth signing token + activate authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HostedAuthConfirmResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfirmTokenV1RecurringAuthTokenConfirmPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Called by recurr.algovoi.co.uk after the customer's wallet has signed and the on-chain transaction has landed. Fires a sanctions screen on the wallet address (pre-activation gate) and writes authority_signed + authority_confirmed audit-chain events. Idempotent: re-confirms with the same on_chain_address return 200 with the existing row; mismatched address returns 409.
    /// </remarks>
    public Task<HostedAuthConfirmResponse> ConfirmTokenV1RecurringAuthTokenConfirmPost(ConfirmTokenV1RecurringAuthTokenConfirmPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/auth/{token}/confirm"),
            [new TemplateParam("token", request.Token)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<HostedAuthConfirmResponse>(),
            ConfirmTokenV1RecurringAuthTokenConfirmPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve hosted-auth signing token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HostedAuthResolveResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResolveTokenV1RecurringAuthTokenGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public endpoint consumed by recurr.algovoi.co.uk to render the Authority Summary Card. Returns 410 Gone in constant time for any not-found / expired / consumed token to prevent enumeration.
    /// </remarks>
    public Task<HostedAuthResolveResponse> ResolveTokenV1RecurringAuthTokenGet(ResolveTokenV1RecurringAuthTokenGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/auth/{token}"),
            [new TemplateParam("token", request.Token)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<HostedAuthResolveResponse>(),
            ResolveTokenV1RecurringAuthTokenGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
