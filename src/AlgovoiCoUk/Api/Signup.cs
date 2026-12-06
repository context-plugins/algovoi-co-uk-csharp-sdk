using System;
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
using AlgovoiCoUk.Requests.Signup;

namespace AlgovoiCoUk.Api;

public sealed class Signup
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Signup(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Cloud Signup Proxy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CloudSignupProxyCloudSignupCreatePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Proxy email/cloud signup request to control plane.
    /// <para>
    /// Rate limited at 5/hour per real client IP — same enforcement as wallet signup.
    /// </para>
    /// </remarks>
    public Task<JsonElement> CloudSignupProxyCloudSignupCreatePost(CloudSignupProxyCloudSignupCreatePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cloud-signup/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            CloudSignupProxyCloudSignupCreatePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Signup Proxy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SignupProxySignupCreatePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Proxy wallet signup request to control plane.
    /// <para>
    /// Rate limited at 5/hour per real client IP (via X-Real-IP / X-Forwarded-For).
    /// This limit is the real enforcement point — the control_plane's limiter sees
    /// only the gateway container IP so it's a shared bucket.
    /// </para>
    /// </remarks>
    public Task<JsonElement> SignupProxySignupCreatePost(SignupProxySignupCreatePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/signup/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            SignupProxySignupCreatePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
