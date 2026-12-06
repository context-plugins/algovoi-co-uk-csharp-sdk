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
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Requests.AgentAuth;

namespace AlgovoiCoUk.Api;

public sealed class AgentAuth
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AgentAuth(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Exchange Atb Cert
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TokenResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExchangeAtbCertAuthTokenPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Exchange an ATB ZKP certificate for an agent session token.
    /// <para>
    /// Requires normal API key auth (X-Tenant-Id + Authorization: Bearer )
    /// for this request only. The returned token is used for all subsequent calls
    /// within the session.
    /// </para>
    /// </remarks>
    public Task<TokenResponse> ExchangeAtbCertAuthTokenPost(ExchangeAtbCertAuthTokenPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/auth/token"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TokenResponse>(),
            ExchangeAtbCertAuthTokenPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Session Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SessionStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SessionStatusAuthTokenStatusGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return spend vs cap for a live agent session token.
    /// <para>
    /// Pass the session token as <c>Authorization: Bearer </c>.
    /// This endpoint does NOT require X-Tenant-Id — the tenant_id is read from
    /// the token claims. Returns 401 if the token is invalid or expired.
    /// </para>
    /// </remarks>
    public Task<SessionStatusResponse> SessionStatusAuthTokenStatusGet(SessionStatusAuthTokenStatusGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/auth/token/status"),
            [],
            [],
            [new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SessionStatusResponse>(),
            SessionStatusAuthTokenStatusGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
