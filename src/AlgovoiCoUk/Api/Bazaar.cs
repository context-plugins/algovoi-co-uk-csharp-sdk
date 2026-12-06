using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AlgovoiCoUk.Core;
using AlgovoiCoUk.Core.Authentication;
using AlgovoiCoUk.Core.ErrorResponse;
using AlgovoiCoUk.Core.Exceptions;
using AlgovoiCoUk.Core.Request;
using AlgovoiCoUk.Core.Response;

namespace AlgovoiCoUk.Api;

public sealed class Bazaar
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Bazaar(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Discovery Resources
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the Bazaar-shaped list of x402-payable resources on this
    /// facilitator. See module docstring for schema + scope.
    /// <para>
    /// The Agent Trust Bench has its own Bazaar surface at
    /// https://agent-trust-bench.algovoi.co.uk/discovery/resources since
    /// the bench was extracted to its own service on VM4 (2026-05-09).
    /// This gateway's catalog is now scoped to tenant resources only;
    /// bench resources are advertised by the bench's own discovery
    /// endpoint as the canonical source. A <c>related_facilitators</c> hint
    /// points Bazaar crawlers at the bench so cross-facilitator
    /// discovery still works.
    /// </para>
    /// </remarks>
    public Task<JsonElement> DiscoveryResourcesDiscoveryResourcesGet(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/discovery/resources"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
