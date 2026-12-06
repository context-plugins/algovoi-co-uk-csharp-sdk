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
using AlgovoiCoUk.Requests.Resources;

namespace AlgovoiCoUk.Api;

public sealed class Resources
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Resources(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceResourcesResourceIdGetError"/> when the server returns an error response.</exception>
    public Task<ResourceResponse> GetResourceResourcesResourceIdGet(GetResourceResourcesResourceIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resources/{resource_id}"),
            [new TemplateParam("resource_id", request.ResourceId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResourceResponse>(),
            GetResourceResourcesResourceIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
