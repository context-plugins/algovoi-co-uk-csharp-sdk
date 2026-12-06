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
using AlgovoiCoUk.Requests.PaymentLinks;

namespace AlgovoiCoUk.Api;

public sealed class PaymentLinks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal PaymentLinks(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Create a dynamic payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DynamicPaymentLinkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDynamicPaymentLinkV1PaymentLinksPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a hosted checkout link for a specific fiat amount. The amount is converted to stablecoin (USDC / aUSDC) or native crypto using the tenant's configured network and the live FX rate. The returned <c>checkout_url</c> can be sent directly to the buyer.
    /// </remarks>
    public Task<DynamicPaymentLinkResponse> CreateDynamicPaymentLinkV1PaymentLinksPost(CreateDynamicPaymentLinkV1PaymentLinksPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/payment-links"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DynamicPaymentLinkResponse>(),
            CreateDynamicPaymentLinkV1PaymentLinksPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
