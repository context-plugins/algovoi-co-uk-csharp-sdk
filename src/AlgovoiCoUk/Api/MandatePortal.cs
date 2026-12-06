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
using AlgovoiCoUk.Requests.MandatePortal;

namespace AlgovoiCoUk.Api;

public sealed class MandatePortal
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal MandatePortal(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get Mandate Portal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MandatePortalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMandatePortalMandatePortalMandateIdGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Load public portal view for a mandate.
    /// <para>
    /// Returns balance, status, JWT token (if active), and last 10 charges.
    /// The mandate_id is the user's credential — treat it like an account number.
    /// </para>
    /// </remarks>
    public Task<MandatePortalResponse> GetMandatePortalMandatePortalMandateIdGet(GetMandatePortalMandatePortalMandateIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mandate/portal/{mandate_id}"),
            [new TemplateParam("mandate_id", request.MandateId)],
            [new Param("include_token", request.IncludeToken), new Param("tenant_id", request.TenantId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MandatePortalResponse>(),
            GetMandatePortalMandatePortalMandateIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Portal Topup Capture
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TopupCaptureResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Capture a PayPal payment after buyer approval.
    /// <para>
    /// Idempotent — safe to call again if the first attempt timed out.
    /// </para>
    /// </remarks>
    public Task<TopupCaptureResponse> PortalTopupCaptureMandatePortalMandateIdTopupCapturePost(PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mandate/portal/{mandate_id}/topup/capture"),
            [new TemplateParam("mandate_id", request.MandateId)],
            [new Param("token", request.Token), new Param("tenant_id", request.TenantId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<TopupCaptureResponse>(),
            PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Portal Topup Initiate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TopupInitiateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiate a PayPal top-up for a mandate.
    /// <para>
    /// Returns an approval_url — redirect the user's browser there.
    /// After approval, PayPal redirects to return_url with ?token=.
    /// Then call POST /topup/capture with that token.
    /// </para>
    /// </remarks>
    public Task<TopupInitiateResponse> PortalTopupInitiateMandatePortalMandateIdTopupInitiatePost(PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/mandate/portal/{mandate_id}/topup/initiate"),
            [new TemplateParam("mandate_id", request.MandateId)],
            [new Param("tenant_id", request.TenantId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TopupInitiateResponse>(),
            PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
