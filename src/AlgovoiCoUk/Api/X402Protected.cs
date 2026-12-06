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
using AlgovoiCoUk.Requests.X402Protected;

namespace AlgovoiCoUk.Api;

public sealed class X402Protected
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal X402Protected(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get Protected Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProtectedResourceProtectedResourceIdGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// x402-compliant protected resource endpoint.
    /// <para>
    /// Accepts payment proof via either header (compatible with both specs):
    /// - X-PAYMENT (gateway spec)
    /// - PAYMENT-SIGNATURE (coinbase/x402 spec, used by AlgoVoi extension)
    /// </para>
    /// <list type="bullet">
    ///   <item><description>No payment header → HTTP 402 + PAYMENT-REQUIRED header</description></item>
    ///   <item><description>Payment header → verify on-chain → HTTP 200 + body</description></item>
    /// </list>
    /// </remarks>
    public Task<JsonElement> GetProtectedResourceProtectedResourceIdGet(GetProtectedResourceProtectedResourceIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/protected/{resource_id}"),
            [new TemplateParam("resource_id", request.ResourceId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-payment", request.XPayment),
                new HeaderParam("PAYMENT-SIGNATURE", request.PaymentSignature),
                new HeaderParam("X-ATB-Credential", request.XAtbCredential),
                new HeaderParam("X-ATB-ZK-Credential", request.XAtbZkCredential),
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            GetProtectedResourceProtectedResourceIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
