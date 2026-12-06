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
using AlgovoiCoUk.Requests.PublicResource;

namespace AlgovoiCoUk.Api;

public sealed class PublicResource
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal PublicResource(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Public Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublicResourceRTenantShortIdResourceIdGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public, tenant-scoped x402 resource endpoint. See module docstring.
    /// </remarks>
    public Task<JsonElement> PublicResourceRTenantShortIdResourceIdGet(PublicResourceRTenantShortIdResourceIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/r/{tenant_short_id}/{resource_id}"),
            [
                new TemplateParam("tenant_short_id", request.TenantShortId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [],
            [
                new HeaderParam("X-PAYMENT", request.XPayment),
                new HeaderParam("PAYMENT-SIGNATURE", request.PaymentSignature),
                new HeaderParam("X-ATB-Credential", request.XAtbCredential),
                new HeaderParam("X-ATB-ZK-Credential", request.XAtbZkCredential),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            PublicResourceRTenantShortIdResourceIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
