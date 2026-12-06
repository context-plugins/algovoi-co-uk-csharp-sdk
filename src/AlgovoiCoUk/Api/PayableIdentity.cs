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
using AlgovoiCoUk.Requests.PayableIdentity;

namespace AlgovoiCoUk.Api;

public sealed class PayableIdentity
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal PayableIdentity(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Verify Receipt Post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifyReceiptPostV1ReceiptVerifyPostError"/> when the server returns an error response.</exception>
    public Task<ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi> VerifyReceiptPostV1ReceiptVerifyPost(VerifyReceiptPostV1ReceiptVerifyPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/receipt/verify"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi>(),
            VerifyReceiptPostV1ReceiptVerifyPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
