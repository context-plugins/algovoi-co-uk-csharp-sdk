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
using AlgovoiCoUk.Requests.Mandate;

namespace AlgovoiCoUk.Api;

public sealed class Mandate
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Mandate(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Mandate Pay
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MandatePayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MandatePayMandatePayPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pay for a resource using a mandate JWT.
    /// <para>
    /// The mandate JWT is passed as a standard HTTP Bearer token.
    /// No X-Tenant-Id header is required — mandate tokens are cross-tenant.
    /// </para>
    /// <para>
    /// On success, the mandate's balance_minor is debited and an on-chain transfer
    /// from AlgoVoi's hot wallet to the merchant is executed. The response contains
    /// a signed access_token granting access to the resource.
    /// </para>
    /// </remarks>
    public Task<MandatePayResponse> MandatePayMandatePayPost(MandatePayMandatePayPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mandate/pay"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MandatePayResponse>(),
            MandatePayMandatePayPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
