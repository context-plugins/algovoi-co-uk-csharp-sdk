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
using AlgovoiCoUk.Requests.X402;

namespace AlgovoiCoUk.Api;

public sealed class X402
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal X402(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Challenge
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ChallengeResponseAlgoVoiGatewayX402Api"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ChallengeX402ChallengePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return payment instructions using per-resource price/network and per-tenant payout address.
    /// </remarks>
    public Task<ChallengeResponseAlgoVoiGatewayX402Api> ChallengeX402ChallengePost(ChallengeX402ChallengePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/x402/challenge"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ChallengeResponseAlgoVoiGatewayX402Api>(),
            ChallengeX402ChallengePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyResponseAlgoVoiGatewayX402Api"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifyX402VerifyPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submit tx_id for verification using per-tenant payout address as expected receiver.
    /// </remarks>
    public Task<VerifyResponseAlgoVoiGatewayX402Api> VerifyX402VerifyPost(VerifyX402VerifyPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/x402/verify"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<VerifyResponseAlgoVoiGatewayX402Api>(),
            VerifyX402VerifyPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
