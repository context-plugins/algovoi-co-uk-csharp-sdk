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
using AlgovoiCoUk.Requests.Payouts;

namespace AlgovoiCoUk.Api;

public sealed class Payouts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Payouts(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Initiate on-chain payout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PayoutCreateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePayoutV1PayoutsPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiate an on-chain transfer from the tenant's custodial balance.
    /// <para>
    /// Idempotent on ``reference``: submitting the same reference twice returns
    /// the original payout_id + tx_id without re-broadcasting to the chain.
    /// </para>
    /// <para>
    /// Supported networks (MVP): algorand_mainnet, voi_mainnet (USDC / aUSDC).
    /// currency must be USD (USDC peg assumed 1:1).
    /// </para>
    /// </remarks>
    public Task<PayoutCreateResponse> CreatePayoutV1PayoutsPost(CreatePayoutV1PayoutsPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/payouts"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PayoutCreateResponse>(),
            CreatePayoutV1PayoutsPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
