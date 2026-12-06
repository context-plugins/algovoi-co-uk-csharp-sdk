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
using AlgovoiCoUk.Requests.AtbLicense;

namespace AlgovoiCoUk.Api;

public sealed class AtbLicense
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AtbLicense(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Activate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActivateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivateAtbLicenseActivatePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Issue a Falcon-signed activation token for an atb-zkp-service operator.
    /// <para>
    /// The returned token must be verified by the container against the AlgoVoi
    /// license public key before the service will start. Tokens are bound to the
    /// operator's DID and nonce — replay of a stolen token fails nonce validation
    /// on the container side.
    /// </para>
    /// </remarks>
    public Task<ActivateResponse> ActivateAtbLicenseActivatePost(ActivateAtbLicenseActivatePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/atb/license/activate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ActivateResponse>(),
            ActivateAtbLicenseActivatePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
