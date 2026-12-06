using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AlgovoiCoUk.Core;
using AlgovoiCoUk.Core.Authentication;
using AlgovoiCoUk.Core.ErrorResponse;
using AlgovoiCoUk.Core.Exceptions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Core.Request;
using AlgovoiCoUk.Core.Response;
using AlgovoiCoUk.Errors;
using AlgovoiCoUk.Requests.MeshFederation;

namespace AlgovoiCoUk.Api;

public sealed class MeshFederation
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal MeshFederation(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Info
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Unauthenticated liveness probe the installer hits before provisioning.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> InfoSuiteStoreMeshFedInfoGet(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/suite-store/mesh-fed/info"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Provision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProvisionSuiteStoreMeshFedProvisionPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return ``{cert_b64, kid, expires_at, namespace, wheelhouse_hint}`` for a valid customer licence.
    /// <para>
    /// 403 if the licence is missing/expired/revoked/not entitled; 502 if fulfilment is unreachable.
    /// Rate-limited by the gateway's global per-IP limiter; the licence check is the real control.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ProvisionSuiteStoreMeshFedProvisionPost(ProvisionSuiteStoreMeshFedProvisionPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/suite-store/mesh-fed/provision"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ProvisionSuiteStoreMeshFedProvisionPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
