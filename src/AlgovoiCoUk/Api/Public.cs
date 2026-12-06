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
using AlgovoiCoUk.Requests.Public;

namespace AlgovoiCoUk.Api;

public sealed class Public
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Public(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Public Cancel Commit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublicCancelCommitSubscriptionCancelSecretCancelPostError"/> when the server returns an error response.</exception>
    public Task<string> PublicCancelCommitSubscriptionCancelSecretCancelPost(PublicCancelCommitSubscriptionCancelSecretCancelPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/subscription/{cancel_secret}/cancel"),
            [new TemplateParam("cancel_secret", request.CancelSecret)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            PlainTextResponse.CreateString(),
            PublicCancelCommitSubscriptionCancelSecretCancelPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Public Cancel Page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublicCancelPageSubscriptionCancelSecretCancelGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public page — single-use cancel link given to customer at signup.
    /// GET shows a confirmation page; POST commits the cancellation.
    /// </remarks>
    public Task<string> PublicCancelPageSubscriptionCancelSecretCancelGet(PublicCancelPageSubscriptionCancelSecretCancelGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/subscription/{cancel_secret}/cancel"),
            [new TemplateParam("cancel_secret", request.CancelSecret)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            PlainTextResponse.CreateString(),
            PublicCancelPageSubscriptionCancelSecretCancelGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
