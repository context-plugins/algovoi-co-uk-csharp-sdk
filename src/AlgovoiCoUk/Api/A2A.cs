using System;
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
using AlgovoiCoUk.Requests.A2A;

namespace AlgovoiCoUk.Api;

public sealed class A2A
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal A2A(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Scoped Auth Receipts Profile
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<JsonElement> ScopedAuthReceiptsProfileExtScopedAuthorizationReceiptsV1Head(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext/scoped-authorization-receipts/v1"),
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

    /// <summary>
    /// A2A
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<JsonElement> A2AA2APost(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/a2a"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A2A Gibberlink
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="A2AGibberlinkA2AGibberlinkPostError"/> when the server returns an error response.</exception>
    public Task<JsonElement> A2AGibberlinkA2AGibberlinkPost(A2AGibberlinkA2AGibberlinkPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/a2a/gibberlink"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            A2AGibberlinkA2AGibberlinkPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A2A Hint
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A GET probe gets a helpful pointer rather than a bare 405; the real transport is POST.
    /// </remarks>
    public Task<JsonElement> A2AHintA2AGet(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/a2a"),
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

    /// <summary>
    /// A2A Jsonrpc
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="A2AJsonrpcA2AJsonrpcPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A2A JSON-RPC 2.0 endpoint (advertised as the JSONRPC interface).
    /// </remarks>
    public Task<JsonElement> A2AJsonrpcA2AJsonrpcPost(A2AJsonrpcA2AJsonrpcPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/a2a/jsonrpc"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            A2AJsonrpcA2AJsonrpcPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelTaskTasksTaskIdCancelPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancel a task. Since AlgoVoi tasks complete synchronously, only
    /// tasks in 'submitted' or 'working' state can be cancelled.
    /// Completed/failed tasks return TaskNotCancelable.
    /// </remarks>
    public Task<JsonElement> CancelTaskTasksTaskIdCancelPost(CancelTaskTasksTaskIdCancelPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{task_id}:cancel"),
            [new TemplateParam("task_id", request.TaskId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            CancelTaskTasksTaskIdCancelPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Push Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Push notifications are not supported (capabilities.pushNotifications=false).
    /// </remarks>
    public Task<JsonElement> DeleteTasksByTaskIdPushNotificationConfigsByConfigId(DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{task_id}/pushNotificationConfigs/{config_id}"),
            [new TemplateParam("task_id", request.TaskId), new TemplateParam("config_id", request.ConfigId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Extended Agent Card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExtendedAgentCardExtendedAgentCardGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Authenticated extended agent card.
    /// Returns the base card enriched with tenant-specific endpoint info.
    /// </remarks>
    public Task<JsonElement> ExtendedAgentCardExtendedAgentCardGet(ExtendedAgentCardExtendedAgentCardGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/extendedAgentCard"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            ExtendedAgentCardExtendedAgentCardGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Push Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTasksByTaskIdPushNotificationConfigsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Push notifications are not supported (capabilities.pushNotifications=false).
    /// </remarks>
    public Task<JsonElement> GetTasksByTaskIdPushNotificationConfigs(GetTasksByTaskIdPushNotificationConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{task_id}/pushNotificationConfigs"),
            [new TemplateParam("task_id", request.TaskId)],
            [new Param("config_id", request.ConfigId), new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            GetTasksByTaskIdPushNotificationConfigsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTaskTasksTaskIdGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current state of a task by ID (serialized to the negotiated version).
    /// </remarks>
    public Task<JsonElement> GetTaskTasksTaskIdGet(GetTaskTasksTaskIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{task_id}"),
            [new TemplateParam("task_id", request.TaskId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            GetTaskTasksTaskIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scoped Auth Receipts Profile
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task HeadExtScopedAuthorizationReceiptsV1(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext/scoped-authorization-receipts/v1"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Head,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTasksTasksGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List recent tasks for this session. Returns tasks from the in-process store
    /// (TTL 10 minutes), serialized to the negotiated A2A version.
    /// </remarks>
    public Task<JsonElement> ListTasksTasksGet(ListTasksTasksGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            ListTasksTasksGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Message Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MessageStreamMessageStreamPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Streaming is not supported (capabilities.streaming=false) — return a
    /// typed UnsupportedOperation error (400) rather than a bare 404/405.
    /// </remarks>
    public Task<JsonElement> MessageStreamMessageStreamPost(MessageStreamMessageStreamPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/message:stream"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            MessageStreamMessageStreamPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Push Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Push notifications are not supported (capabilities.pushNotifications=false).
    /// </remarks>
    public Task<JsonElement> PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGet(PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{task_id}/pushNotificationConfigs/{config_id}"),
            [new TemplateParam("task_id", request.TaskId), new TemplateParam("config_id", request.ConfigId)],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Push Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Push notifications are not supported (capabilities.pushNotifications=false).
    /// </remarks>
    public Task<JsonElement> PushNotificationConfigTasksTaskIdPushNotificationConfigsPost(PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{task_id}/pushNotificationConfigs"),
            [new TemplateParam("task_id", request.TaskId)],
            [new Param("config_id", request.ConfigId), new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendMessageMessageSendPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Send a message to the AlgoVoi payment agent (A2A HTTP+JSON binding).
    /// <para>
    /// Returns the completed Task as the bare resource, serialized to the
    /// negotiated A2A version (0.3 or 1.0). The AlgoVoi payment skills
    /// (verify-payment, create-checkout, check-status, post-twitter-checkout) are
    /// invoked via a <c>skill</c> marker in a DataPart; a skill-less message is
    /// acknowledged with a completed task.
    /// </para>
    /// </remarks>
    public Task<JsonElement> SendMessageMessageSendPost(SendMessageMessageSendPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/message:send"),
            [],
            [new Param("tenant_id", request.TenantId)],
            [
                new HeaderParam("x-tenant-id", request.XTenantId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            SendMessageMessageSendPostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
