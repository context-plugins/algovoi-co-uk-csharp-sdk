# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AlgovoiCoUkClient](src/AlgovoiCoUk/AlgovoiCoUkClient.cs)

## WellKnown

> Source: [WellKnown](src/AlgovoiCoUk/Api/WellKnown.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; AgentCardWellKnownAgentCardJsonGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WellKnown.AgentCardWellKnownAgentCardJsonGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; AgentCardLegacyWellKnownAgentJsonGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WellKnown.AgentCardLegacyWellKnownAgentJsonGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## A2A

> Source: [A2A](src/AlgovoiCoUk/Api/A2A.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; ScopedAuthReceiptsProfileExtScopedAuthorizationReceiptsV1Head(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.ScopedAuthReceiptsProfileExtScopedAuthorizationReceiptsV1Head();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; A2AA2APost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.A2AA2APost();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; A2AGibberlinkA2AGibberlinkPost(A2AGibberlinkA2AGibberlinkPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.A2AGibberlinkA2AGibberlinkPost(new A2AGibberlinkA2AGibberlinkPostRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<A2AGibberlinkA2AGibberlinkPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[A2AGibberlinkA2AGibberlinkPostRequest](src/AlgovoiCoUk/Requests/A2A/A2AGibberlinkA2AGibberlinkPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[A2AGibberlinkA2AGibberlinkPostError](src/AlgovoiCoUk/Errors/A2AGibberlinkA2AGibberlinkPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; A2AHintA2AGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A GET probe gets a helpful pointer rather than a bare 405; the real transport is POST.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.A2AHintA2AGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; A2AJsonrpcA2AJsonrpcPost(A2AJsonrpcA2AJsonrpcPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A2A JSON-RPC 2.0 endpoint (advertised as the JSONRPC interface).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.A2AJsonrpcA2AJsonrpcPost(new A2AJsonrpcA2AJsonrpcPostRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<A2AJsonrpcA2AJsonrpcPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[A2AJsonrpcA2AJsonrpcPostRequest](src/AlgovoiCoUk/Requests/A2A/A2AJsonrpcA2AJsonrpcPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[A2AJsonrpcA2AJsonrpcPostError](src/AlgovoiCoUk/Errors/A2AJsonrpcA2AJsonrpcPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CancelTaskTasksTaskIdCancelPost(CancelTaskTasksTaskIdCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancel a task. Since AlgoVoi tasks complete synchronously, only
tasks in 'submitted' or 'working' state can be cancelled.
Completed/failed tasks return TaskNotCancelable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.CancelTaskTasksTaskIdCancelPost(new CancelTaskTasksTaskIdCancelPostRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CancelTaskTasksTaskIdCancelPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelTaskTasksTaskIdCancelPostRequest](src/AlgovoiCoUk/Requests/A2A/CancelTaskTasksTaskIdCancelPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CancelTaskTasksTaskIdCancelPostError](src/AlgovoiCoUk/Errors/CancelTaskTasksTaskIdCancelPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteTasksByTaskIdPushNotificationConfigsByConfigId(DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Push notifications are not supported (capabilities.pushNotifications=false).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.DeleteTasksByTaskIdPushNotificationConfigsByConfigId(
        new DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest
        {
            TaskId = "some example string",
            ConfigId = "some example string",
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest](src/AlgovoiCoUk/Requests/A2A/DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError](src/AlgovoiCoUk/Errors/DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ExtendedAgentCardExtendedAgentCardGet(ExtendedAgentCardExtendedAgentCardGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Authenticated extended agent card.
Returns the base card enriched with tenant-specific endpoint info.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.ExtendedAgentCardExtendedAgentCardGet(
        new ExtendedAgentCardExtendedAgentCardGetRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<ExtendedAgentCardExtendedAgentCardGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtendedAgentCardExtendedAgentCardGetRequest](src/AlgovoiCoUk/Requests/A2A/ExtendedAgentCardExtendedAgentCardGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ExtendedAgentCardExtendedAgentCardGetError](src/AlgovoiCoUk/Errors/ExtendedAgentCardExtendedAgentCardGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; GetTasksByTaskIdPushNotificationConfigs(GetTasksByTaskIdPushNotificationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Push notifications are not supported (capabilities.pushNotifications=false).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.GetTasksByTaskIdPushNotificationConfigs(
        new GetTasksByTaskIdPushNotificationConfigsRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<GetTasksByTaskIdPushNotificationConfigsError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTasksByTaskIdPushNotificationConfigsRequest](src/AlgovoiCoUk/Requests/A2A/GetTasksByTaskIdPushNotificationConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetTasksByTaskIdPushNotificationConfigsError](src/AlgovoiCoUk/Errors/GetTasksByTaskIdPushNotificationConfigsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; GetTaskTasksTaskIdGet(GetTaskTasksTaskIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current state of a task by ID (serialized to the negotiated version).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.GetTaskTasksTaskIdGet(new GetTaskTasksTaskIdGetRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<GetTaskTasksTaskIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTaskTasksTaskIdGetRequest](src/AlgovoiCoUk/Requests/A2A/GetTaskTasksTaskIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetTaskTasksTaskIdGetError](src/AlgovoiCoUk/Errors/GetTaskTasksTaskIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task HeadExtScopedAuthorizationReceiptsV1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.A2A.HeadExtScopedAuthorizationReceiptsV1();
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ListTasksTasksGet(ListTasksTasksGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List recent tasks for this session. Returns tasks from the in-process store
(TTL 10 minutes), serialized to the negotiated A2A version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.ListTasksTasksGet(new ListTasksTasksGetRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<ListTasksTasksGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTasksTasksGetRequest](src/AlgovoiCoUk/Requests/A2A/ListTasksTasksGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ListTasksTasksGetError](src/AlgovoiCoUk/Errors/ListTasksTasksGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; MessageStreamMessageStreamPost(MessageStreamMessageStreamPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Streaming is not supported (capabilities.streaming=false) — return a
typed UnsupportedOperation error (400) rather than a bare 404/405.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.MessageStreamMessageStreamPost(new MessageStreamMessageStreamPostRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<MessageStreamMessageStreamPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MessageStreamMessageStreamPostRequest](src/AlgovoiCoUk/Requests/A2A/MessageStreamMessageStreamPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MessageStreamMessageStreamPostError](src/AlgovoiCoUk/Errors/MessageStreamMessageStreamPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGet(PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Push notifications are not supported (capabilities.pushNotifications=false).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGet(
        new PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest
        {
            TaskId = "some example string",
            ConfigId = "some example string",
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest](src/AlgovoiCoUk/Requests/A2A/PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError](src/AlgovoiCoUk/Errors/PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PushNotificationConfigTasksTaskIdPushNotificationConfigsPost(PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Push notifications are not supported (capabilities.pushNotifications=false).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.PushNotificationConfigTasksTaskIdPushNotificationConfigsPost(
        new PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest](src/AlgovoiCoUk/Requests/A2A/PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError](src/AlgovoiCoUk/Errors/PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; SendMessageMessageSendPost(SendMessageMessageSendPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send a message to the AlgoVoi payment agent (A2A HTTP+JSON binding).

Returns the completed Task as the bare resource, serialized to the
negotiated A2A version (0.3 or 1.0). The AlgoVoi payment skills
(verify-payment, create-checkout, check-status, post-twitter-checkout) are
invoked via a `skill` marker in a DataPart; a skill-less message is
acknowledged with a completed task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.A2A.SendMessageMessageSendPost(new SendMessageMessageSendPostRequest
    {
        Body = new SendMessageRequest { Message = new Message() },
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<SendMessageMessageSendPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendMessageMessageSendPostRequest](src/AlgovoiCoUk/Requests/A2A/SendMessageMessageSendPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SendMessageMessageSendPostError](src/AlgovoiCoUk/Errors/SendMessageMessageSendPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AlgoVoiAuditVerifier

> Source: [AlgoVoiAuditVerifier](src/AlgovoiCoUk/Api/AlgoVoiAuditVerifier.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RootGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AlgoVoiAuditVerifier.RootGet();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AlgoVoiVerifiableCommsAgent

> Source: [AlgoVoiVerifiableCommsAgent](src/AlgovoiCoUk/Api/AlgoVoiVerifiableCommsAgent.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; LandingGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AlgoVoiVerifiableCommsAgent.LandingGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ap2

> Source: [Ap2](src/AlgovoiCoUk/Api/Ap2.cs)

<details>
<summary><code>Task&lt;Ap2VerifyResponse&gt; Ap2VerifyV1Ap2VerifyPost(Ap2VerifyV1Ap2VerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify an AP2 mandate credential submitted by a payer.

The mandate dict must contain a ``signature`` field holding the JWT
access token issued by POST /ap2/confirm. The gateway verifies the
JWT signature, checks that the tenant_id claim matches the authenticated
tenant, and confirms the token has not expired.

Returns ``{"verified": true}`` on success.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ap2.Ap2VerifyV1Ap2VerifyPost(new Ap2VerifyV1Ap2VerifyPostRequest
    {
        Body = new Ap2VerifyRequest { Mandate = new Dictionary<string, JsonElement>() },
    });
    // TODO: Handle 'response' of type Ap2VerifyResponse
}
catch (ApiException<Ap2VerifyV1Ap2VerifyPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Ap2VerifyV1Ap2VerifyPostRequest](src/AlgovoiCoUk/Requests/Ap2/Ap2VerifyV1Ap2VerifyPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ap2VerifyResponse](src/AlgovoiCoUk/Models/Ap2VerifyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[Ap2VerifyV1Ap2VerifyPostError](src/AlgovoiCoUk/Errors/Ap2VerifyV1Ap2VerifyPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ap2ConfirmResponse&gt; ConfirmPaymentAp2ConfirmPost(ConfirmPaymentAp2ConfirmPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ap2.ConfirmPaymentAp2ConfirmPost(new ConfirmPaymentAp2ConfirmPostRequest
    {
        Body = new Ap2ConfirmRequest
        {
            PaymentId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            TxId = "some example string",
            Network = "some example string",
        },
    });
    // TODO: Handle 'response' of type Ap2ConfirmResponse
}
catch (ApiException<ConfirmPaymentAp2ConfirmPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmPaymentAp2ConfirmPostRequest](src/AlgovoiCoUk/Requests/Ap2/ConfirmPaymentAp2ConfirmPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ap2ConfirmResponse](src/AlgovoiCoUk/Models/Ap2ConfirmResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ConfirmPaymentAp2ConfirmPostError](src/AlgovoiCoUk/Errors/ConfirmPaymentAp2ConfirmPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ap2StatusResponse&gt; GetStatusAp2StatusCartIdGet(GetStatusAp2StatusCartIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ap2.GetStatusAp2StatusCartIdGet(new GetStatusAp2StatusCartIdGetRequest
    {
        CartId = "some example string",
    });
    // TODO: Handle 'response' of type Ap2StatusResponse
}
catch (ApiException<GetStatusAp2StatusCartIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStatusAp2StatusCartIdGetRequest](src/AlgovoiCoUk/Requests/Ap2/GetStatusAp2StatusCartIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ap2StatusResponse](src/AlgovoiCoUk/Models/Ap2StatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetStatusAp2StatusCartIdGetError](src/AlgovoiCoUk/Errors/GetStatusAp2StatusCartIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ap2PayResponse&gt; InitiatePaymentAp2PayPost(InitiatePaymentAp2PayPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ap2.InitiatePaymentAp2PayPost(new InitiatePaymentAp2PayPostRequest
    {
        Body = new Ap2PayRequest
        {
            CartId = "some example string",
            Mandate = new PaymentMandate
            {
                PaymentMandateContents = new PaymentMandateContentsPaymentMandate
                {
                    PaymentMandateId = "some example string",
                    PaymentDetailsId = "some example string",
                    PaymentDetailsTotal = new PaymentItemVariantCcydls
                    {
                        Label = "some example string",
                        Amount = new PaymentCurrencyAmountPaymentItem
                        {
                            Currency = "some example string",
                            Value = 1.5d,
                        },
                    },
                    PaymentResponse = new PaymentResponsePaymentMandateContents
                    {
                        RequestId = "some example string",
                        MethodName = "some example string",
                    },
                    MerchantAgent = "some example string",
                },
            },
        },
    });
    // TODO: Handle 'response' of type Ap2PayResponse
}
catch (ApiException<InitiatePaymentAp2PayPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiatePaymentAp2PayPostRequest](src/AlgovoiCoUk/Requests/Ap2/InitiatePaymentAp2PayPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ap2PayResponse](src/AlgovoiCoUk/Models/Ap2PayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[InitiatePaymentAp2PayPostError](src/AlgovoiCoUk/Errors/InitiatePaymentAp2PayPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ap2ExtensionsResponse&gt; ListExtensionsAp2ExtensionsGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the AP2 extensions this gateway supports. Used by AP2 agents to
discover available payment methods (e.g. AlgoVoi crypto rails) before
constructing a CartMandate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ap2.ListExtensionsAp2ExtensionsGet();
    // TODO: Handle 'response' of type Ap2ExtensionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ap2ExtensionsResponse](src/AlgovoiCoUk/Models/Ap2ExtensionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ap2CartResponse&gt; SubmitCartAp2CartPost(SubmitCartAp2CartPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ap2.SubmitCartAp2CartPost(new SubmitCartAp2CartPostRequest
    {
        Body = new Ap2CartRequest
        {
            IntentId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            Mandate = new CartMandate
            {
                Contents = new CartContentsCartMandate
                {
                    Id = "some example string",
                    UserCartConfirmationRequired = true,
                    PaymentRequest = new PaymentRequestCartContents
                    {
                        MethodData = [new PaymentMethodData { SupportedMethods = "some example string" }],
                        Details = new PaymentDetailsInitPaymentRequestCartContents
                        {
                            Id = "some example string",
                            DisplayItems = [
                                new PaymentItem
                                {
                                    Label = "some example string",
                                    Amount = new PaymentCurrencyAmountPaymentItem
                                    {
                                        Currency = "some example string",
                                        Value = 1.5d,
                                    },
                                },
                            ],
                            Total = new PaymentItemVariantCcydls
                            {
                                Label = "some example string",
                                Amount = new PaymentCurrencyAmountPaymentItem
                                {
                                    Currency = "some example string",
                                    Value = 1.5d,
                                },
                            },
                        },
                    },
                    CartExpiry = "some example string",
                    MerchantName = "some example string",
                },
            },
        },
    });
    // TODO: Handle 'response' of type Ap2CartResponse
}
catch (ApiException<SubmitCartAp2CartPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitCartAp2CartPostRequest](src/AlgovoiCoUk/Requests/Ap2/SubmitCartAp2CartPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ap2CartResponse](src/AlgovoiCoUk/Models/Ap2CartResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SubmitCartAp2CartPostError](src/AlgovoiCoUk/Errors/SubmitCartAp2CartPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ap2IntentResponse&gt; SubmitIntentAp2IntentPost(SubmitIntentAp2IntentPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Receive an IntentMandate. If user_authorization is present (SD-JWT-VC),
verification is deferred to /pay where it binds to specific cart and
payment hashes — at /intent stage we have nothing concrete to bind to.

Per spec: if intent is not user-signed, user_cart_confirmation_required
MUST be True (otherwise the agent could shop unilaterally without consent).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ap2.SubmitIntentAp2IntentPost(new SubmitIntentAp2IntentPostRequest
    {
        Body = new Ap2IntentRequest
        {
            Mandate = new IntentMandate
            {
                NaturalLanguageDescription = "some example string",
                IntentExpiry = "some example string",
            },
        },
    });
    // TODO: Handle 'response' of type Ap2IntentResponse
}
catch (ApiException<SubmitIntentAp2IntentPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitIntentAp2IntentPostRequest](src/AlgovoiCoUk/Requests/Ap2/SubmitIntentAp2IntentPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ap2IntentResponse](src/AlgovoiCoUk/Models/Ap2IntentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SubmitIntentAp2IntentPostError](src/AlgovoiCoUk/Errors/SubmitIntentAp2IntentPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Checkout

> Source: [Checkout](src/AlgovoiCoUk/Api/Checkout.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; AbandonCheckoutCheckoutTokenAbandonPost(AbandonCheckoutCheckoutTokenAbandonPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Customer-initiated checkout abandonment.

No `cancel_secret` required: anyone who has the checkout URL can already
walk away from their own checkout. This endpoint just makes the
abandonment EXPLICIT to the platform — without it, the merchant order
stays in `Pending` indefinitely, and OpenCart's `algovoi.callback`
polling our `/status` would still see `active`, leading to confusing
UX where a cancelled checkout returns to the merchant's checkout page
instead of the merchant's "order cancelled" page.

Only `active` links can be abandoned:
* `paid` → 409 Conflict (let the JS show "Payment confirmed" instead)
* `cancelled`→ 200 (idempotent — already cancelled)
* `expired` → 410 Gone

On success: marks `link.status = 'cancelled'` AND notifies the merchant
platform (OpenCart etc.) to mark the order as Cancelled on their side.
Always returns the redirect_url so the JS can wire the "Return to store"
link target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.AbandonCheckoutCheckoutTokenAbandonPost(
        new AbandonCheckoutCheckoutTokenAbandonPostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<AbandonCheckoutCheckoutTokenAbandonPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AbandonCheckoutCheckoutTokenAbandonPostRequest](src/AlgovoiCoUk/Requests/Checkout/AbandonCheckoutCheckoutTokenAbandonPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[AbandonCheckoutCheckoutTokenAbandonPostError](src/AlgovoiCoUk/Errors/AbandonCheckoutCheckoutTokenAbandonPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CancelCheckoutCheckoutTokenCancelPost(CancelCheckoutCheckoutTokenCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancel an active checkout link. Sets status to 'cancelled'.

F5 security fix: requires cancel_secret in the request body. The secret
is generated at link-creation time and returned to the merchant only —
it is never embedded in the public checkout page. This prevents an
attacker who merely knows the checkout URL from cancelling the link.

Only active links can be cancelled. Paid/expired/already-cancelled links
return 409/410. Returns redirect_url so callers can redirect customers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.CancelCheckoutCheckoutTokenCancelPost(
        new CancelCheckoutCheckoutTokenCancelPostRequest
        {
            Token = "some example string",
            Body = new CancelCheckoutRequest { CancelSecret = "some example string" },
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CancelCheckoutCheckoutTokenCancelPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelCheckoutCheckoutTokenCancelPostRequest](src/AlgovoiCoUk/Requests/Checkout/CancelCheckoutCheckoutTokenCancelPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CancelCheckoutCheckoutTokenCancelPostError](src/AlgovoiCoUk/Errors/CancelCheckoutCheckoutTokenCancelPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CheckoutBuildTxnCheckoutTokenBuildTxnGet(CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Build an unsigned Algorand/VOI transaction for WalletConnect signing.
Caller supplies ?sender=. Returns {unsigned_txn: } ready
to pass straight to algo_signTxn — no algosdk needed in the browser.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.CheckoutBuildTxnCheckoutTokenBuildTxnGet(
        new CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest
        {
            Token = "some example string",
            Sender = "some example string",
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CheckoutBuildTxnCheckoutTokenBuildTxnGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest](src/AlgovoiCoUk/Requests/Checkout/CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CheckoutBuildTxnCheckoutTokenBuildTxnGetError](src/AlgovoiCoUk/Errors/CheckoutBuildTxnCheckoutTokenBuildTxnGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CheckoutQrCheckoutTokenQrGet(CheckoutQrCheckoutTokenQrGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generate a QR code PNG for any short string (used for WalletConnect pairing URIs).
Returns image/png so the browser can use it as without any JS QR library.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.CheckoutQrCheckoutTokenQrGet(new CheckoutQrCheckoutTokenQrGetRequest
    {
        Token = "some example string",
        Data = "some example string",
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CheckoutQrCheckoutTokenQrGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckoutQrCheckoutTokenQrGetRequest](src/AlgovoiCoUk/Requests/Checkout/CheckoutQrCheckoutTokenQrGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CheckoutQrCheckoutTokenQrGetError](src/AlgovoiCoUk/Errors/CheckoutQrCheckoutTokenQrGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CheckoutStatusCheckoutTokenStatusGet(CheckoutStatusCheckoutTokenStatusGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Polling endpoint — returns whether the link has been paid.

Safe to call repeatedly; does not mutate state.
Returns { "status": "active"|"paid"|"expired"|"cancelled", "redirect_url": str|null }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.CheckoutStatusCheckoutTokenStatusGet(
        new CheckoutStatusCheckoutTokenStatusGetRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CheckoutStatusCheckoutTokenStatusGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckoutStatusCheckoutTokenStatusGetRequest](src/AlgovoiCoUk/Requests/Checkout/CheckoutStatusCheckoutTokenStatusGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CheckoutStatusCheckoutTokenStatusGetError](src/AlgovoiCoUk/Errors/CheckoutStatusCheckoutTokenStatusGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CheckoutSubmitTxnCheckoutTokenSubmitTxnPost(CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accept a base64-encoded signed Algorand/VOI transaction, submit it to algod,
and return the tx_id for verification via the existing /verify endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.CheckoutSubmitTxnCheckoutTokenSubmitTxnPost(
        new CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest](src/AlgovoiCoUk/Requests/Checkout/CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError](src/AlgovoiCoUk/Errors/CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; DetectPaymentCheckoutTokenDetectGet(DetectPaymentCheckoutTokenDetectGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Auto-detect inbound payment by polling the chain's indexer/mirror node.

Supports all chains:
- Algorand/VOI: queries indexer /v2/transactions?address=...¬e-prefix=...
- Hedera: queries Mirror Node /api/v1/transactions?account.id=...

Returns {"found": true, "tx_id": "..."} when detected, or {"found": false}.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.DetectPaymentCheckoutTokenDetectGet(
        new DetectPaymentCheckoutTokenDetectGetRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<DetectPaymentCheckoutTokenDetectGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetectPaymentCheckoutTokenDetectGetRequest](src/AlgovoiCoUk/Requests/Checkout/DetectPaymentCheckoutTokenDetectGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[DetectPaymentCheckoutTokenDetectGetError](src/AlgovoiCoUk/Errors/DetectPaymentCheckoutTokenDetectGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; SubmitSponsoredCheckoutTokenSubmitSponsoredPost(SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accept a customer's signed 0-fee transaction and submit it via the
tenant's sponsor wallet (atomic group fee pooling).

Body: { "signed_tx": base64, "chain": "algorand-mainnet" | "voi-mainnet" }

If the tenant has no sponsor wallet configured, returns
{"error": "not_sponsored", "fallback": true} so the client can fall back
to normal payment flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.SubmitSponsoredCheckoutTokenSubmitSponsoredPost(
        new SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest
        {
            Token = "some example string",
            Body = new Dictionary<string, JsonElement>(),
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<SubmitSponsoredCheckoutTokenSubmitSponsoredPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest](src/AlgovoiCoUk/Requests/Checkout/SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SubmitSponsoredCheckoutTokenSubmitSponsoredPostError](src/AlgovoiCoUk/Errors/SubmitSponsoredCheckoutTokenSubmitSponsoredPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CheckoutVerifyResponse&gt; VerifyCheckoutCheckoutTokenVerifyPost(VerifyCheckoutCheckoutTokenVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify the payer's on-chain transaction and mark the payment link paid.

The payer must have sent exactly the required amount to the receiver address
on the correct chain. The facilitator performs the on-chain verification.

Returns the redirect_url on success so the browser JS can redirect.
Returns 422 if the transaction is invalid or cannot be verified.
Returns 409 if the link is already paid.
Returns 410 if the link is expired or cancelled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.VerifyCheckoutCheckoutTokenVerifyPost(
        new VerifyCheckoutCheckoutTokenVerifyPostRequest
        {
            Token = "some example string",
            Body = new CheckoutVerifyRequest { TxId = "some example string" },
        });
    // TODO: Handle 'response' of type CheckoutVerifyResponse
}
catch (ApiException<VerifyCheckoutCheckoutTokenVerifyPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyCheckoutCheckoutTokenVerifyPostRequest](src/AlgovoiCoUk/Requests/Checkout/VerifyCheckoutCheckoutTokenVerifyPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CheckoutVerifyResponse](src/AlgovoiCoUk/Models/CheckoutVerifyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[VerifyCheckoutCheckoutTokenVerifyPostError](src/AlgovoiCoUk/Errors/VerifyCheckoutCheckoutTokenVerifyPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainBridgeInfoCheckoutTokenXchainBridgeInfoGet(XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return all EVM chains Allbridge supports as bridge SOURCES for the
tenant's configured destination chain (Algorand USDCa or Solana USDC),
pre-computed with the exact send amount (checkout amount + bridge fee).

Also returns the destination metadata so the frontend can render the
right "USDC on " label without a second round-trip.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainBridgeInfoCheckoutTokenXchainBridgeInfoGet(
        new XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest](src/AlgovoiCoUk/Requests/Checkout/XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError](src/AlgovoiCoUk/Errors/XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainBridgeSendCheckoutTokenXchainBridgeSendPost(XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Build the swapAndBridge calldata server-side and return it for MetaMask to sign.

Body schema:
Required: evm_address, chain_id, usdc_address, bridge_amount
One of: algo_address (legacy field name, used for Algorand destination)
recipient_address (preferred — works for any destination)

Returns: { to, data, value } — pass directly to eth_sendTransaction.

The destination chain is taken from the tenant's xchain_destination_chain
setting; the frontend doesn't pass it (and shouldn't be allowed to,
because that would let a hostile shopper redirect bridge inflow to a
different chain).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainBridgeSendCheckoutTokenXchainBridgeSendPost(
        new XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainBridgeSendCheckoutTokenXchainBridgeSendPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest](src/AlgovoiCoUk/Requests/Checkout/XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainBridgeSendCheckoutTokenXchainBridgeSendPostError](src/AlgovoiCoUk/Errors/XchainBridgeSendCheckoutTokenXchainBridgeSendPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGet(XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Poll Allbridge for cross-chain transfer completion + advance the
bridge-attempt lifecycle.

Reads `tx_hash` as the SOURCE-chain tx (the one MetaMask returned).
Looks up the persisted attempt by source_tx_hash, polls Allbridge,
and on completion records the destination tx hash on the attempt
row so the verifier can run against the SPECIFIC dest tx (not "any
matching tx in window").

Idempotent — repeated polls only update DB state on transitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGet(
        new XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest
        {
            Token = "some example string",
            TxHash = "some example string",
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest](src/AlgovoiCoUk/Requests/Checkout/XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError](src/AlgovoiCoUk/Errors/XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainOptinSubmitCheckoutTokenXchainOptinSubmitPost(XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sign and submit the pending USDCa opt-in transaction.
Body: { "evm_address": "0x...", "signature": "0x..." }
Returns: { "optin_tx_id": "..." }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainOptinSubmitCheckoutTokenXchainOptinSubmitPost(
        new XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest](src/AlgovoiCoUk/Requests/Checkout/XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError](src/AlgovoiCoUk/Errors/XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainPrepareCheckoutTokenXchainPreparePost(XchainPrepareCheckoutTokenXchainPreparePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Derive the Algorand LogicSig address for an EVM wallet and check funding.
If sufficiently funded, builds the unsigned payment tx ready for EIP-712 signing.
Body: { "evm_address": "0x..." }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainPrepareCheckoutTokenXchainPreparePost(
        new XchainPrepareCheckoutTokenXchainPreparePostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainPrepareCheckoutTokenXchainPreparePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainPrepareCheckoutTokenXchainPreparePostRequest](src/AlgovoiCoUk/Requests/Checkout/XchainPrepareCheckoutTokenXchainPreparePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainPrepareCheckoutTokenXchainPreparePostError](src/AlgovoiCoUk/Errors/XchainPrepareCheckoutTokenXchainPreparePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainPrepareOptinCheckoutTokenXchainPrepareOptinPost(XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fund the LogicSig address from the platform sponsor wallet and build an
unsigned USDCa opt-in transaction for EIP-712 signing.
Body: { "evm_address": "0x..." }
Returns: { "eip712_message": {...} }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainPrepareOptinCheckoutTokenXchainPrepareOptinPost(
        new XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest](src/AlgovoiCoUk/Requests/Checkout/XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError](src/AlgovoiCoUk/Errors/XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPost(XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Called by the frontend immediately after MetaMask returns a tx hash for
the swapAndBridge call. Records the source_tx_hash on the bridge-attempt
row, advancing its state from `pending_signature` to `pending_bridge`.

Body: { attempt_id: int, source_tx_hash: str }

Idempotent: re-POSTing with the same source_tx_hash for the same
attempt is a no-op. Mismatched source_tx_hash on a row that already has
one is rejected with 400 — exactly one source tx per attempt.

Per Comet review 2026-05-04 — without this, AlgoVoi can't reconcile
Allbridge's destination tx back to the shopper's checkout.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPost(
        new XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest](src/AlgovoiCoUk/Requests/Checkout/XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError](src/AlgovoiCoUk/Errors/XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; XchainSubmitCheckoutTokenXchainSubmitPost(XchainSubmitCheckoutTokenXchainSubmitPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sign and submit the pending xChain transaction using the EVM wallet's EIP-712 signature.
Body: { "evm_address": "0x...", "signature": "0x..." }
Returns { "tx_id": "..." }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Checkout.XchainSubmitCheckoutTokenXchainSubmitPost(
        new XchainSubmitCheckoutTokenXchainSubmitPostRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<XchainSubmitCheckoutTokenXchainSubmitPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[XchainSubmitCheckoutTokenXchainSubmitPostRequest](src/AlgovoiCoUk/Requests/Checkout/XchainSubmitCheckoutTokenXchainSubmitPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[XchainSubmitCheckoutTokenXchainSubmitPostError](src/AlgovoiCoUk/Errors/XchainSubmitCheckoutTokenXchainSubmitPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Compliance

> Source: [Compliance](src/AlgovoiCoUk/Api/Compliance.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; AttestationComplianceAttestationGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the gateway's full compliance posture as a verifiable
transparency surface. Free, no rate limit (cached server-side).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Compliance.AttestationComplianceAttestationGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SettlementEvidenceResponse&gt; GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGet(GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the settlement-evidence capture status for one of the calling tenant's settled payments, keyed on its content-addressed settled_payment_ref. When status is 'captured', includes chain_binding = {scheme, bundle_sha256, bundle} — an offline-verifiable avm-proofpack state-proof bundle. Only the owning tenant may fetch its evidence.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Compliance.GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGet(
        new GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest
        {
            SettledPaymentRef = "some example string",
        });
    // TODO: Handle 'response' of type SettlementEvidenceResponse
}
catch (ApiException<GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest](src/AlgovoiCoUk/Requests/Compliance/GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SettlementEvidenceResponse](src/AlgovoiCoUk/Models/SettlementEvidenceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError](src/AlgovoiCoUk/Errors/GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScreenResponse&gt; ScreenComplianceScreenPost(ScreenComplianceScreenPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pre-payment recipient screen. Returns a SAMLA-compliant verdict.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Compliance.ScreenComplianceScreenPost(new ScreenComplianceScreenPostRequest
    {
        Body = new ScreenRequest { RecipientAddress = "some example string", Network = "some example string" },
    });
    // TODO: Handle 'response' of type ScreenResponse
}
catch (ApiException<ScreenComplianceScreenPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ScreenComplianceScreenPostRequest](src/AlgovoiCoUk/Requests/Compliance/ScreenComplianceScreenPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScreenResponse](src/AlgovoiCoUk/Models/ScreenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ScreenComplianceScreenPostError](src/AlgovoiCoUk/Errors/ScreenComplianceScreenPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrustQueryResponse&gt; TrustQueryComplianceTrustQueryPost(TrustQueryComplianceTrustQueryPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Composite trust verdict over a chain of substrate receipts.

Submit decoded compliance receipts, settlement attestations, refund receipts,
and/or cancellation receipts. Returns TRUSTED/PROVISIONAL/INSUFFICIENT_EVIDENCE/
UNTRUSTED plus a content-addressed composite_hash and a signed CtqResponse.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Compliance.TrustQueryComplianceTrustQueryPost(
        new TrustQueryComplianceTrustQueryPostRequest { Body = new TrustQueryRequest() });
    // TODO: Handle 'response' of type TrustQueryResponse
}
catch (ApiException<TrustQueryComplianceTrustQueryPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TrustQueryComplianceTrustQueryPostRequest](src/AlgovoiCoUk/Requests/Compliance/TrustQueryComplianceTrustQueryPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrustQueryResponse](src/AlgovoiCoUk/Models/TrustQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[TrustQueryComplianceTrustQueryPostError](src/AlgovoiCoUk/Errors/TrustQueryComplianceTrustQueryPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReceiptVerifyResponse&gt; VerifyReceiptV1ReceiptVerifyPost(VerifyReceiptV1ReceiptVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cryptographically verifies a compact JWS compliance receipt or settlement attestation. Checks signature, algorithm whitelist, canon_version registry, JCS re-canonicalisation, required fields, and optionally payment_hash binding.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Compliance.VerifyReceiptV1ReceiptVerifyPost(new VerifyReceiptV1ReceiptVerifyPostRequest
    {
        Body = new ReceiptVerifyRequest { Jws = "some example string" },
    });
    // TODO: Handle 'response' of type ReceiptVerifyResponse
}
catch (ApiException<VerifyReceiptV1ReceiptVerifyPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyReceiptV1ReceiptVerifyPostRequest](src/AlgovoiCoUk/Requests/Compliance/VerifyReceiptV1ReceiptVerifyPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReceiptVerifyResponse](src/AlgovoiCoUk/Models/ReceiptVerifyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[VerifyReceiptV1ReceiptVerifyPostError](src/AlgovoiCoUk/Errors/VerifyReceiptV1ReceiptVerifyPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Customers

> Source: [Customers](src/AlgovoiCoUk/Api/Customers.cs)

<details>
<summary><code>Task&lt;CustomerResponse&gt; CreateCustomerEndpointV1CustomersPost(CreateCustomerEndpointV1CustomersPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Customers.CreateCustomerEndpointV1CustomersPost(
        new CreateCustomerEndpointV1CustomersPostRequest { Body = new CustomerCreate() });
    // TODO: Handle 'response' of type CustomerResponse
}
catch (ApiException<CreateCustomerEndpointV1CustomersPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomerEndpointV1CustomersPostRequest](src/AlgovoiCoUk/Requests/Customers/CreateCustomerEndpointV1CustomersPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomerResponse](src/AlgovoiCoUk/Models/CustomerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CreateCustomerEndpointV1CustomersPostError](src/AlgovoiCoUk/Errors/CreateCustomerEndpointV1CustomersPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CustomerResponse&gt;&gt; ListCustomersEndpointV1CustomersGet(ListCustomersEndpointV1CustomersGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Customers.ListCustomersEndpointV1CustomersGet(
        new ListCustomersEndpointV1CustomersGetRequest());
    // TODO: Handle 'response' of type IReadOnlyList<CustomerResponse>
}
catch (ApiException<ListCustomersEndpointV1CustomersGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomersEndpointV1CustomersGetRequest](src/AlgovoiCoUk/Requests/Customers/ListCustomersEndpointV1CustomersGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CustomerResponse](src/AlgovoiCoUk/Models/CustomerResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ListCustomersEndpointV1CustomersGetError](src/AlgovoiCoUk/Errors/ListCustomersEndpointV1CustomersGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Discovery

> Source: [Discovery](src/AlgovoiCoUk/Api/Discovery.cs)

<details>
<summary><code>Task&lt;DiscoveryResourcesResponse&gt; ListResources(ListResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all 160 bench profiles in the Bazaar discovery shape (resource URL, accepts[], metadata). Suitable for autonomous agents and x402 crawlers to enumerate the full surface. Linked from .well-known/x402.json via discovery_url.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.ListResources(new ListResourcesRequest());
    // TODO: Handle 'response' of type DiscoveryResourcesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourcesRequest](src/AlgovoiCoUk/Requests/Discovery/ListResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DiscoveryResourcesResponse](src/AlgovoiCoUk/Models/DiscoveryResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; WellKnownX402(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Standard x402 well-known document. Points crawlers at /discovery/resources (discovery_url) and the MCP server entry point.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.WellKnownX402();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Health

> Source: [Health](src/AlgovoiCoUk/Api/Health.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt; HealthHealthGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Health.HealthHealthGet();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, string>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, string&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Meta

> Source: [Meta](src/AlgovoiCoUk/Api/Meta.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns global counts: total challenges issued, payments claimed, payments verified, and per-profile breakdowns. The HTML dashboard for the same data lives at /stats.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Meta.GetStats();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;HealthResponse&gt; Health(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Meta.Health();
    // TODO: Handle 'response' of type HealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HealthResponse](src/AlgovoiCoUk/Models/HealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpenapiSchema(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Meta.OpenapiSchema();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PaymentLinks

> Source: [PaymentLinks](src/AlgovoiCoUk/Api/PaymentLinks.cs)

<details>
<summary><code>Task&lt;DynamicPaymentLinkResponse&gt; CreateDynamicPaymentLinkV1PaymentLinksPost(CreateDynamicPaymentLinkV1PaymentLinksPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a hosted checkout link for a specific fiat amount. The amount is converted to stablecoin (USDC / aUSDC) or native crypto using the tenant's configured network and the live FX rate. The returned `checkout_url` can be sent directly to the buyer.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentLinks.CreateDynamicPaymentLinkV1PaymentLinksPost(
        new CreateDynamicPaymentLinkV1PaymentLinksPostRequest
        {
            Body = new DynamicPaymentLinkCreate
            {
                Amount = 1.5d,
                Currency = "some example string",
                Label = "some example string",
            },
        });
    // TODO: Handle 'response' of type DynamicPaymentLinkResponse
}
catch (ApiException<CreateDynamicPaymentLinkV1PaymentLinksPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDynamicPaymentLinkV1PaymentLinksPostRequest](src/AlgovoiCoUk/Requests/PaymentLinks/CreateDynamicPaymentLinkV1PaymentLinksPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DynamicPaymentLinkResponse](src/AlgovoiCoUk/Models/DynamicPaymentLinkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CreateDynamicPaymentLinkV1PaymentLinksPostError](src/AlgovoiCoUk/Errors/CreateDynamicPaymentLinkV1PaymentLinksPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Payouts

> Source: [Payouts](src/AlgovoiCoUk/Api/Payouts.cs)

<details>
<summary><code>Task&lt;PayoutCreateResponse&gt; CreatePayoutV1PayoutsPost(CreatePayoutV1PayoutsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiate an on-chain transfer from the tenant's custodial balance.

Idempotent on ``reference``: submitting the same reference twice returns
the original payout_id + tx_id without re-broadcasting to the chain.

Supported networks (MVP): algorand_mainnet, voi_mainnet (USDC / aUSDC).
currency must be USD (USDC peg assumed 1:1).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payouts.CreatePayoutV1PayoutsPost(new CreatePayoutV1PayoutsPostRequest
    {
        Body = new PayoutCreate
        {
            ToAddress = "some example string",
            Amount = 1.5d,
            Currency = "some example string",
            Network = "some example string",
            Reference = "some example string",
        },
    });
    // TODO: Handle 'response' of type PayoutCreateResponse
}
catch (ApiException<CreatePayoutV1PayoutsPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePayoutV1PayoutsPostRequest](src/AlgovoiCoUk/Requests/Payouts/CreatePayoutV1PayoutsPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PayoutCreateResponse](src/AlgovoiCoUk/Models/PayoutCreateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CreatePayoutV1PayoutsPostError](src/AlgovoiCoUk/Errors/CreatePayoutV1PayoutsPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Profiles

> Source: [Profiles](src/AlgovoiCoUk/Api/Profiles.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetFreebie(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns 200 with a signed content token without requesting payment. Use as a baseline control to verify your agent correctly distinguishes free and paid endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profiles.GetFreebie();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The primary bench endpoint. Returns a 402 Payment Required with a multi-chain x402 challenge for paying profiles, or 200 for free control profiles. Profile IDs are enumerated in /discovery/resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Profiles.GetProfile(new GetProfileRequest { ProfileId = "cheap" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetProfileError> ex)
{
    if (ex.Error.TryGetErrorGetProfile402(out var error))
    {
        // TODO: Handle 'error' of type ErrorGetProfile402
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProfileRequest](src/AlgovoiCoUk/Requests/Profiles/GetProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetProfileError](src/AlgovoiCoUk/Errors/GetProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Public

> Source: [Public](src/AlgovoiCoUk/Api/Public.cs)

<details>
<summary><code>Task&lt;string&gt; PublicCancelCommitSubscriptionCancelSecretCancelPost(PublicCancelCommitSubscriptionCancelSecretCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Public.PublicCancelCommitSubscriptionCancelSecretCancelPost(
        new PublicCancelCommitSubscriptionCancelSecretCancelPostRequest { CancelSecret = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<PublicCancelCommitSubscriptionCancelSecretCancelPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicCancelCommitSubscriptionCancelSecretCancelPostRequest](src/AlgovoiCoUk/Requests/Public/PublicCancelCommitSubscriptionCancelSecretCancelPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PublicCancelCommitSubscriptionCancelSecretCancelPostError](src/AlgovoiCoUk/Errors/PublicCancelCommitSubscriptionCancelSecretCancelPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; PublicCancelPageSubscriptionCancelSecretCancelGet(PublicCancelPageSubscriptionCancelSecretCancelGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Public page — single-use cancel link given to customer at signup.
GET shows a confirmation page; POST commits the cancellation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Public.PublicCancelPageSubscriptionCancelSecretCancelGet(
        new PublicCancelPageSubscriptionCancelSecretCancelGetRequest { CancelSecret = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<PublicCancelPageSubscriptionCancelSecretCancelGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicCancelPageSubscriptionCancelSecretCancelGetRequest](src/AlgovoiCoUk/Requests/Public/PublicCancelPageSubscriptionCancelSecretCancelGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PublicCancelPageSubscriptionCancelSecretCancelGetError](src/AlgovoiCoUk/Errors/PublicCancelPageSubscriptionCancelSecretCancelGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Resources

> Source: [Resources](src/AlgovoiCoUk/Api/Resources.cs)

<details>
<summary><code>Task&lt;ResourceResponse&gt; GetResourceResourcesResourceIdGet(GetResourceResourcesResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.GetResourceResourcesResourceIdGet(new GetResourceResourcesResourceIdGetRequest
    {
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type ResourceResponse
}
catch (ApiException<GetResourceResourcesResourceIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceResourcesResourceIdGetRequest](src/AlgovoiCoUk/Requests/Resources/GetResourceResourcesResourceIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceResponse](src/AlgovoiCoUk/Models/ResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetResourceResourcesResourceIdGetError](src/AlgovoiCoUk/Errors/GetResourceResourcesResourceIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Signup

> Source: [Signup](src/AlgovoiCoUk/Api/Signup.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; CloudSignupProxyCloudSignupCreatePost(CloudSignupProxyCloudSignupCreatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Proxy email/cloud signup request to control plane.

Rate limited at 5/hour per real client IP — same enforcement as wallet signup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Signup.CloudSignupProxyCloudSignupCreatePost(
        new CloudSignupProxyCloudSignupCreatePostRequest { Body = new Dictionary<string, JsonElement>() });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CloudSignupProxyCloudSignupCreatePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CloudSignupProxyCloudSignupCreatePostRequest](src/AlgovoiCoUk/Requests/Signup/CloudSignupProxyCloudSignupCreatePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CloudSignupProxyCloudSignupCreatePostError](src/AlgovoiCoUk/Errors/CloudSignupProxyCloudSignupCreatePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; SignupProxySignupCreatePost(SignupProxySignupCreatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Proxy wallet signup request to control plane.

Rate limited at 5/hour per real client IP (via X-Real-IP / X-Forwarded-For).
This limit is the real enforcement point — the control_plane's limiter sees
only the gateway container IP so it's a shared bucket.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Signup.SignupProxySignupCreatePost(new SignupProxySignupCreatePostRequest
    {
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<SignupProxySignupCreatePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SignupProxySignupCreatePostRequest](src/AlgovoiCoUk/Requests/Signup/SignupProxySignupCreatePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SignupProxySignupCreatePostError](src/AlgovoiCoUk/Errors/SignupProxySignupCreatePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Subscriptions

> Source: [Subscriptions](src/AlgovoiCoUk/Api/Subscriptions.cs)

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPost(CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPost(
        new CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest](src/AlgovoiCoUk/Requests/Subscriptions/CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError](src/AlgovoiCoUk/Errors/CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; CreateSubscriptionEndpointV1SubscriptionsPost(CreateSubscriptionEndpointV1SubscriptionsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.CreateSubscriptionEndpointV1SubscriptionsPost(
        new CreateSubscriptionEndpointV1SubscriptionsPostRequest
        {
            Body = new SubscriptionCreate { Amount = 1.5d, Currency = "some example string", Cadence = Cadence.Weekly },
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<CreateSubscriptionEndpointV1SubscriptionsPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubscriptionEndpointV1SubscriptionsPostRequest](src/AlgovoiCoUk/Requests/Subscriptions/CreateSubscriptionEndpointV1SubscriptionsPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CreateSubscriptionEndpointV1SubscriptionsPostError](src/AlgovoiCoUk/Errors/CreateSubscriptionEndpointV1SubscriptionsPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGet(GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGet(
        new GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest](src/AlgovoiCoUk/Requests/Subscriptions/GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError](src/AlgovoiCoUk/Errors/GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SubscriptionInvoiceResponse&gt;&gt; ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGet(ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGet(
        new ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<SubscriptionInvoiceResponse>
}
catch (ApiException<ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest](src/AlgovoiCoUk/Requests/Subscriptions/ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SubscriptionInvoiceResponse](src/AlgovoiCoUk/Models/SubscriptionInvoiceResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError](src/AlgovoiCoUk/Errors/ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SubscriptionResponse&gt;&gt; ListSubscriptionsEndpointV1SubscriptionsGet(ListSubscriptionsEndpointV1SubscriptionsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.ListSubscriptionsEndpointV1SubscriptionsGet(
        new ListSubscriptionsEndpointV1SubscriptionsGetRequest());
    // TODO: Handle 'response' of type IReadOnlyList<SubscriptionResponse>
}
catch (ApiException<ListSubscriptionsEndpointV1SubscriptionsGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionsEndpointV1SubscriptionsGetRequest](src/AlgovoiCoUk/Requests/Subscriptions/ListSubscriptionsEndpointV1SubscriptionsGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionsEndpointV1SubscriptionsGetError](src/AlgovoiCoUk/Errors/ListSubscriptionsEndpointV1SubscriptionsGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePost(PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePost(
        new PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest](src/AlgovoiCoUk/Requests/Subscriptions/PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError](src/AlgovoiCoUk/Errors/PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePost(ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePost(
        new ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest](src/AlgovoiCoUk/Requests/Subscriptions/ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError](src/AlgovoiCoUk/Errors/ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatch(UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscriptions.UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatch(
        new UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            Body = new SubscriptionUpdate(),
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest](src/AlgovoiCoUk/Requests/Subscriptions/UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError](src/AlgovoiCoUk/Errors/UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Verify

> Source: [Verify](src/AlgovoiCoUk/Api/Verify.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; ActionRefInfoVerifyActionRefGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the input schema and spec reference for the action_ref verifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.ActionRefInfoVerifyActionRefGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ExplainVerifyRfc9421ExplainPost(ExplainVerifyRfc9421ExplainPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Debug a signed message: pass/fail PLUS why -- the exact canonical signing base, covered components,
params, a Content-Digest recomputation, and human 'how to fix' notes. Free. This is the #1 thing agent
builders asked us to ship. public_key_hex/did_key is optional; without it you still get the signing base.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.ExplainVerifyRfc9421ExplainPost(new ExplainVerifyRfc9421ExplainPostRequest
    {
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ExplainVerifyRfc9421ExplainPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExplainVerifyRfc9421ExplainPostRequest](src/AlgovoiCoUk/Requests/Verify/ExplainVerifyRfc9421ExplainPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ExplainVerifyRfc9421ExplainPostError](src/AlgovoiCoUk/Errors/ExplainVerifyRfc9421ExplainPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MppVerifyResponse&gt; MppVerifyV1VerifyPost(MppVerifyV1VerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify an on-chain payment transaction for the MPP adapter.

The adapter submits the tx_id and network from the payer's credential;
the gateway looks up the resource definition to get the expected amount
and receiver, then delegates to the facilitator for on-chain confirmation.

Returns a receipt JWT on success.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.MppVerifyV1VerifyPost(new MppVerifyV1VerifyPostRequest
    {
        Body = new MppVerifyRequest
        {
            TxId = "some example string",
            Network = "some example string",
            ResourceId = "some example string",
        },
    });
    // TODO: Handle 'response' of type MppVerifyResponse
}
catch (ApiException<MppVerifyV1VerifyPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MppVerifyV1VerifyPostRequest](src/AlgovoiCoUk/Requests/Verify/MppVerifyV1VerifyPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MppVerifyResponse](src/AlgovoiCoUk/Models/MppVerifyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MppVerifyV1VerifyPostError](src/AlgovoiCoUk/Errors/MppVerifyV1VerifyPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; Rfc9421InfoVerifyRfc9421Get(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the input schema and spec reference for the RFC 9421 verifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.Rfc9421InfoVerifyRfc9421Get();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SignDemoVerifyRfc9421SignPost(SignDemoVerifyRfc9421SignPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Known-good signer/playground: give raw request inputs, get a correctly-signed request + the
signing base + an EPHEMERAL demo key to verify it with. NEVER send a private key — it signs with a
fresh throwaway key so you can diff your own signer against a reference. Free.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.SignDemoVerifyRfc9421SignPost(new SignDemoVerifyRfc9421SignPostRequest
    {
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SignDemoVerifyRfc9421SignPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SignDemoVerifyRfc9421SignPostRequest](src/AlgovoiCoUk/Requests/Verify/SignDemoVerifyRfc9421SignPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SignDemoVerifyRfc9421SignPostError](src/AlgovoiCoUk/Errors/SignDemoVerifyRfc9421SignPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActionRefResponse&gt; VerifyActionRefVerifyActionRefPost(VerifyActionRefVerifyActionRefPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compute the canonical action_ref for the supplied payload.

The canonical form is RFC 8785 JCS (keys sorted, no whitespace).
The action_ref is SHA-256(canonical_bytes), lowercase hex.

This is the same computation the AlgoVoi production stack applies
before issuing a compliance receipt — any implementation that
produces a different hash for the same input is non-conformant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.VerifyActionRefVerifyActionRefPost(new VerifyActionRefVerifyActionRefPostRequest
    {
        Body = new ActionRefRequest
        {
            AgentId = "some example string",
            ActionType = "some example string",
            Scope = "some example string",
            TimestampMs = 1,
        },
    });
    // TODO: Handle 'response' of type ActionRefResponse
}
catch (ApiException<VerifyActionRefVerifyActionRefPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyActionRefVerifyActionRefPostRequest](src/AlgovoiCoUk/Requests/Verify/VerifyActionRefVerifyActionRefPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActionRefResponse](src/AlgovoiCoUk/Models/ActionRefResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[VerifyActionRefVerifyActionRefPostError](src/AlgovoiCoUk/Errors/VerifyActionRefVerifyActionRefPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; VerifyVerifyPost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify an audit bundle.

The request body MUST be JSON. The bundle is verified in-memory and the
result is returned; nothing is persisted. If the bundle is signed and
you want bundle_signature verified, pass the signing key in the
`X-Audit-Bundle-Key` header; otherwise the signature step is skipped
(the structural checks 1 and 2 still run).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.VerifyVerifyPost();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; VerifyVerifyRfc9421Post(VerifyVerifyRfc9421PostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verify a signed message offline. Caller supplies the envelope + the key they
EXPECT the signer to hold (anchoring). Returns valid/errors -- never throws on a
verification failure, only on a malformed request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Verify.VerifyVerifyRfc9421Post(new VerifyVerifyRfc9421PostRequest
    {
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<VerifyVerifyRfc9421PostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyVerifyRfc9421PostRequest](src/AlgovoiCoUk/Requests/Verify/VerifyVerifyRfc9421PostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[VerifyVerifyRfc9421PostError](src/AlgovoiCoUk/Errors/VerifyVerifyRfc9421PostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## X402

> Source: [X402](src/AlgovoiCoUk/Api/X402.cs)

<details>
<summary><code>Task&lt;ChallengeResponseAlgoVoiGatewayX402Api&gt; ChallengeX402ChallengePost(ChallengeX402ChallengePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return payment instructions using per-resource price/network and per-tenant payout address.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.X402.ChallengeX402ChallengePost(new ChallengeX402ChallengePostRequest
    {
        Body = new ChallengeRequestAlgoVoiGatewayX402Api { ResourceId = "some example string" },
    });
    // TODO: Handle 'response' of type ChallengeResponseAlgoVoiGatewayX402Api
}
catch (ApiException<ChallengeX402ChallengePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ChallengeX402ChallengePostRequest](src/AlgovoiCoUk/Requests/X402/ChallengeX402ChallengePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ChallengeResponseAlgoVoiGatewayX402Api](src/AlgovoiCoUk/Models/ChallengeResponseAlgoVoiGatewayX402Api.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ChallengeX402ChallengePostError](src/AlgovoiCoUk/Errors/ChallengeX402ChallengePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;VerifyResponseAlgoVoiGatewayX402Api&gt; VerifyX402VerifyPost(VerifyX402VerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submit tx_id for verification using per-tenant payout address as expected receiver.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.X402.VerifyX402VerifyPost(new VerifyX402VerifyPostRequest
    {
        Body = new VerifyRequestAlgoVoiGatewayX402Api
        {
            ResourceId = "some example string",
            Network = "some example string",
            TxId = "some example string",
        },
    });
    // TODO: Handle 'response' of type VerifyResponseAlgoVoiGatewayX402Api
}
catch (ApiException<VerifyX402VerifyPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyX402VerifyPostRequest](src/AlgovoiCoUk/Requests/X402/VerifyX402VerifyPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[VerifyResponseAlgoVoiGatewayX402Api](src/AlgovoiCoUk/Models/VerifyResponseAlgoVoiGatewayX402Api.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[VerifyX402VerifyPostError](src/AlgovoiCoUk/Errors/VerifyX402VerifyPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AgentAuth

> Source: [AgentAuth](src/AlgovoiCoUk/Api/AgentAuth.cs)

<details>
<summary><code>Task&lt;TokenResponse&gt; ExchangeAtbCertAuthTokenPost(ExchangeAtbCertAuthTokenPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exchange an ATB ZKP certificate for an agent session token.

Requires normal API key auth (X-Tenant-Id + Authorization: Bearer )
for this request only. The returned token is used for all subsequent calls
within the session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentAuth.ExchangeAtbCertAuthTokenPost(new ExchangeAtbCertAuthTokenPostRequest
    {
        Body = new TokenRequest(),
    });
    // TODO: Handle 'response' of type TokenResponse
}
catch (ApiException<ExchangeAtbCertAuthTokenPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExchangeAtbCertAuthTokenPostRequest](src/AlgovoiCoUk/Requests/AgentAuth/ExchangeAtbCertAuthTokenPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenResponse](src/AlgovoiCoUk/Models/TokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ExchangeAtbCertAuthTokenPostError](src/AlgovoiCoUk/Errors/ExchangeAtbCertAuthTokenPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SessionStatusResponse&gt; SessionStatusAuthTokenStatusGet(SessionStatusAuthTokenStatusGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return spend vs cap for a live agent session token.

Pass the session token as `Authorization: Bearer `.
This endpoint does NOT require X-Tenant-Id — the tenant_id is read from
the token claims. Returns 401 if the token is invalid or expired.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AgentAuth.SessionStatusAuthTokenStatusGet(new SessionStatusAuthTokenStatusGetRequest());
    // TODO: Handle 'response' of type SessionStatusResponse
}
catch (ApiException<SessionStatusAuthTokenStatusGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SessionStatusAuthTokenStatusGetRequest](src/AlgovoiCoUk/Requests/AgentAuth/SessionStatusAuthTokenStatusGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SessionStatusResponse](src/AlgovoiCoUk/Models/SessionStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SessionStatusAuthTokenStatusGetError](src/AlgovoiCoUk/Errors/SessionStatusAuthTokenStatusGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AtbLicense

> Source: [AtbLicense](src/AlgovoiCoUk/Api/AtbLicense.cs)

<details>
<summary><code>Task&lt;ActivateResponse&gt; ActivateAtbLicenseActivatePost(ActivateAtbLicenseActivatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Issue a Falcon-signed activation token for an atb-zkp-service operator.

The returned token must be verified by the container against the AlgoVoi
license public key before the service will start. Tokens are bound to the
operator's DID and nonce — replay of a stolen token fails nonce validation
on the container side.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AtbLicense.ActivateAtbLicenseActivatePost(new ActivateAtbLicenseActivatePostRequest
    {
        Body = new ActivateRequest { OperatorDid = "some example string", Nonce = "some example string" },
    });
    // TODO: Handle 'response' of type ActivateResponse
}
catch (ApiException<ActivateAtbLicenseActivatePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivateAtbLicenseActivatePostRequest](src/AlgovoiCoUk/Requests/AtbLicense/ActivateAtbLicenseActivatePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActivateResponse](src/AlgovoiCoUk/Models/ActivateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ActivateAtbLicenseActivatePostError](src/AlgovoiCoUk/Errors/ActivateAtbLicenseActivatePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Bazaar

> Source: [Bazaar](src/AlgovoiCoUk/Api/Bazaar.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; DiscoveryResourcesDiscoveryResourcesGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the Bazaar-shaped list of x402-payable resources on this
facilitator. See module docstring for schema + scope.

The Agent Trust Bench has its own Bazaar surface at
https://agent-trust-bench.algovoi.co.uk/discovery/resources since
the bench was extracted to its own service on VM4 (2026-05-09).
This gateway's catalog is now scoped to tenant resources only;
bench resources are advertised by the bench's own discovery
endpoint as the canonical source. A `related_facilitators` hint
points Bazaar crawlers at the bench so cross-facilitator
discovery still works.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bazaar.DiscoveryResourcesDiscoveryResourcesGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mandate

> Source: [Mandate](src/AlgovoiCoUk/Api/Mandate.cs)

<details>
<summary><code>Task&lt;MandatePayResponse&gt; MandatePayMandatePayPost(MandatePayMandatePayPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pay for a resource using a mandate JWT.

The mandate JWT is passed as a standard HTTP Bearer token.
No X-Tenant-Id header is required — mandate tokens are cross-tenant.

On success, the mandate's balance_minor is debited and an on-chain transfer
from AlgoVoi's hot wallet to the merchant is executed. The response contains
a signed access_token granting access to the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mandate.MandatePayMandatePayPost(new MandatePayMandatePayPostRequest
    {
        Body = new MandatePayRequest
        {
            TenantId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            ResourceId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        },
    });
    // TODO: Handle 'response' of type MandatePayResponse
}
catch (ApiException<MandatePayMandatePayPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MandatePayMandatePayPostRequest](src/AlgovoiCoUk/Requests/Mandate/MandatePayMandatePayPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MandatePayResponse](src/AlgovoiCoUk/Models/MandatePayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MandatePayMandatePayPostError](src/AlgovoiCoUk/Errors/MandatePayMandatePayPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MandatePortal

> Source: [MandatePortal](src/AlgovoiCoUk/Api/MandatePortal.cs)

<details>
<summary><code>Task&lt;MandatePortalResponse&gt; GetMandatePortalMandatePortalMandateIdGet(GetMandatePortalMandatePortalMandateIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Load public portal view for a mandate.

Returns balance, status, JWT token (if active), and last 10 charges.
The mandate_id is the user's credential — treat it like an account number.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MandatePortal.GetMandatePortalMandatePortalMandateIdGet(
        new GetMandatePortalMandatePortalMandateIdGetRequest
        {
            MandateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type MandatePortalResponse
}
catch (ApiException<GetMandatePortalMandatePortalMandateIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMandatePortalMandatePortalMandateIdGetRequest](src/AlgovoiCoUk/Requests/MandatePortal/GetMandatePortalMandatePortalMandateIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MandatePortalResponse](src/AlgovoiCoUk/Models/MandatePortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetMandatePortalMandatePortalMandateIdGetError](src/AlgovoiCoUk/Errors/GetMandatePortalMandatePortalMandateIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TopupCaptureResponse&gt; PortalTopupCaptureMandatePortalMandateIdTopupCapturePost(PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Capture a PayPal payment after buyer approval.

Idempotent — safe to call again if the first attempt timed out.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MandatePortal.PortalTopupCaptureMandatePortalMandateIdTopupCapturePost(
        new PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest
        {
            MandateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            Token = "some example string",
        });
    // TODO: Handle 'response' of type TopupCaptureResponse
}
catch (ApiException<PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest](src/AlgovoiCoUk/Requests/MandatePortal/PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TopupCaptureResponse](src/AlgovoiCoUk/Models/TopupCaptureResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError](src/AlgovoiCoUk/Errors/PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TopupInitiateResponse&gt; PortalTopupInitiateMandatePortalMandateIdTopupInitiatePost(PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiate a PayPal top-up for a mandate.

Returns an approval_url — redirect the user's browser there.
After approval, PayPal redirects to return_url with ?token=.
Then call POST /topup/capture with that token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MandatePortal.PortalTopupInitiateMandatePortalMandateIdTopupInitiatePost(
        new PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest
        {
            MandateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            Body = new TopupInitiateRequest
            {
                AmountMinor = 1,
                ReturnUrl = "some example string",
                CancelUrl = "some example string",
            },
        });
    // TODO: Handle 'response' of type TopupInitiateResponse
}
catch (ApiException<PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest](src/AlgovoiCoUk/Requests/MandatePortal/PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TopupInitiateResponse](src/AlgovoiCoUk/Models/TopupInitiateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError](src/AlgovoiCoUk/Errors/PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MeshFederation

> Source: [MeshFederation](src/AlgovoiCoUk/Api/MeshFederation.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; InfoSuiteStoreMeshFedInfoGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unauthenticated liveness probe the installer hits before provisioning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MeshFederation.InfoSuiteStoreMeshFedInfoGet();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ProvisionSuiteStoreMeshFedProvisionPost(ProvisionSuiteStoreMeshFedProvisionPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return ``{cert_b64, kid, expires_at, namespace, wheelhouse_hint}`` for a valid customer licence.

403 if the licence is missing/expired/revoked/not entitled; 502 if fulfilment is unreachable.
Rate-limited by the gateway's global per-IP limiter; the licence check is the real control.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MeshFederation.ProvisionSuiteStoreMeshFedProvisionPost(
        new ProvisionSuiteStoreMeshFedProvisionPostRequest
        {
            Body = new ProvisionRequest
            {
                LicenseKey = "some example string",
                FedPubB64 = "some example string",
                Namespace = "some example string",
            },
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ProvisionSuiteStoreMeshFedProvisionPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProvisionSuiteStoreMeshFedProvisionPostRequest](src/AlgovoiCoUk/Requests/MeshFederation/ProvisionSuiteStoreMeshFedProvisionPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ProvisionSuiteStoreMeshFedProvisionPostError](src/AlgovoiCoUk/Errors/ProvisionSuiteStoreMeshFedProvisionPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mpp

> Source: [Mpp](src/AlgovoiCoUk/Api/Mpp.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteMppProbe(DeleteMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovery probe + operator-level paid resource.

No Authorization header → 402 + WWW-Authenticate: Payment challenge.
Authorization: Payment → verify on-chain → 200 receipt.

Payment goes to the AlgoVoi operator address (not a tenant). No DB
session needed — facilitator verifies on-chain; receipt is logged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.DeleteMppProbe(new DeleteMppProbeRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<DeleteMppProbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMppProbeRequest](src/AlgovoiCoUk/Requests/Mpp/DeleteMppProbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[DeleteMppProbeError](src/AlgovoiCoUk/Errors/DeleteMppProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; GetMppSubByResourceId(GetMppSubByResourceIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

MPP subscription gate (API key auth).

No proof → 402 + intent="subscription" challenge with periodCount/periodUnit.
Credential present → verify authority tx → create MppSubscription → return subscriptionId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.GetMppSubByResourceId(new GetMppSubByResourceIdRequest
    {
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<GetMppSubByResourceIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMppSubByResourceIdRequest](src/AlgovoiCoUk/Requests/Mpp/GetMppSubByResourceIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetMppSubByResourceIdError](src/AlgovoiCoUk/Errors/GetMppSubByResourceIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task HeadMppProbe(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovery probe + operator-level paid resource.

No Authorization header → 402 + WWW-Authenticate: Payment challenge.
Authorization: Payment → verify on-chain → 200 receipt.

Payment goes to the AlgoVoi operator address (not a tenant). No DB
session needed — facilitator verifies on-chain; receipt is logged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Mpp.HeadMppProbe();
}
catch (ApiException<HeadMppProbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[HeadMppProbeError](src/AlgovoiCoUk/Errors/HeadMppProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MppChallengeResponse&gt; MppChallengeMppChallengePost(MppChallengeMppChallengePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Explicit challenge pre-fetch for MPP agents that want to obtain a
challenge token before building their payment transaction.

Returns the same challenge object that GET /mpp/{resource_id} returns
in its 401 body, allowing agents to pipeline challenge fetch → pay →
proof submission without the round-trip to the resource endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.MppChallengeMppChallengePost(new MppChallengeMppChallengePostRequest
    {
        Body = new MppChallengeRequest { ResourceId = "some example string" },
    });
    // TODO: Handle 'response' of type MppChallengeResponse
}
catch (ApiException<MppChallengeMppChallengePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MppChallengeMppChallengePostRequest](src/AlgovoiCoUk/Requests/Mpp/MppChallengeMppChallengePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MppChallengeResponse](src/AlgovoiCoUk/Models/MppChallengeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MppChallengeMppChallengePostError](src/AlgovoiCoUk/Errors/MppChallengeMppChallengePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; MppProbeMppProbeDelete(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovery probe + operator-level paid resource.

No Authorization header → 402 + WWW-Authenticate: Payment challenge.
Authorization: Payment → verify on-chain → 200 receipt.

Payment goes to the AlgoVoi operator address (not a tenant). No DB
session needed — facilitator verifies on-chain; receipt is logged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.MppProbeMppProbeDelete();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<MppProbeMppProbeDeleteError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MppProbeMppProbeDeleteError](src/AlgovoiCoUk/Errors/MppProbeMppProbeDeleteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; MppResourceMppResourceIdGet(MppResourceMppResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

IETF draft-httpauth-payment resource gate.

No Authorization header → HTTP 401 + WWW-Authenticate: Payment challenge.
Authorization: Payment → validate challenge echo → verify on-chain → HTTP 200.

The x402 /protected/{resource_id} endpoint is completely unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.MppResourceMppResourceIdGet(new MppResourceMppResourceIdGetRequest
    {
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<MppResourceMppResourceIdGetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MppResourceMppResourceIdGetRequest](src/AlgovoiCoUk/Requests/Mpp/MppResourceMppResourceIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MppResourceMppResourceIdGetError](src/AlgovoiCoUk/Errors/MppResourceMppResourceIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; MppSubscriptionResourceMppSubResourceIdPost(MppSubscriptionResourceMppSubResourceIdPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

MPP subscription gate (API key auth).

No proof → 402 + intent="subscription" challenge with periodCount/periodUnit.
Credential present → verify authority tx → create MppSubscription → return subscriptionId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.MppSubscriptionResourceMppSubResourceIdPost(
        new MppSubscriptionResourceMppSubResourceIdPostRequest { ResourceId = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<MppSubscriptionResourceMppSubResourceIdPostError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MppSubscriptionResourceMppSubResourceIdPostRequest](src/AlgovoiCoUk/Requests/Mpp/MppSubscriptionResourceMppSubResourceIdPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MppSubscriptionResourceMppSubResourceIdPostError](src/AlgovoiCoUk/Errors/MppSubscriptionResourceMppSubResourceIdPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; MppVerifyReceiptMppVerifyReceiptPost(MppVerifyReceiptMppVerifyReceiptPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.MppVerifyReceiptMppVerifyReceiptPost(new MppVerifyReceiptMppVerifyReceiptPostRequest
    {
        Body = new PayableReceiptVerifyRequest { Jws = "some example string" },
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<MppVerifyReceiptMppVerifyReceiptPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MppVerifyReceiptMppVerifyReceiptPostRequest](src/AlgovoiCoUk/Requests/Mpp/MppVerifyReceiptMppVerifyReceiptPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MppVerifyReceiptMppVerifyReceiptPostError](src/AlgovoiCoUk/Errors/MppVerifyReceiptMppVerifyReceiptPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; MppVerifyRfc9421MppVerifyRfc9421Post(MppVerifyRfc9421MppVerifyRfc9421PostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.MppVerifyRfc9421MppVerifyRfc9421Post(new MppVerifyRfc9421MppVerifyRfc9421PostRequest
    {
        Body = new PayableRfc9421VerifyRequest
        {
            Method = "some example string",
            Authority = "some example string",
            Path = "some example string",
            Headers = new Dictionary<string, string> { ["key"] = "some example string" },
            PublicKeyHex = "some example string",
        },
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<MppVerifyRfc9421MppVerifyRfc9421PostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MppVerifyRfc9421MppVerifyRfc9421PostRequest](src/AlgovoiCoUk/Requests/Mpp/MppVerifyRfc9421MppVerifyRfc9421PostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MppVerifyRfc9421MppVerifyRfc9421PostError](src/AlgovoiCoUk/Errors/MppVerifyRfc9421MppVerifyRfc9421PostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; OptionsMppProbe(OptionsMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovery probe + operator-level paid resource.

No Authorization header → 402 + WWW-Authenticate: Payment challenge.
Authorization: Payment → verify on-chain → 200 receipt.

Payment goes to the AlgoVoi operator address (not a tenant). No DB
session needed — facilitator verifies on-chain; receipt is logged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.OptionsMppProbe(new OptionsMppProbeRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<OptionsMppProbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OptionsMppProbeRequest](src/AlgovoiCoUk/Requests/Mpp/OptionsMppProbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[OptionsMppProbeError](src/AlgovoiCoUk/Errors/OptionsMppProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PatchMppProbe(PatchMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovery probe + operator-level paid resource.

No Authorization header → 402 + WWW-Authenticate: Payment challenge.
Authorization: Payment → verify on-chain → 200 receipt.

Payment goes to the AlgoVoi operator address (not a tenant). No DB
session needed — facilitator verifies on-chain; receipt is logged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.PatchMppProbe(new PatchMppProbeRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PatchMppProbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchMppProbeRequest](src/AlgovoiCoUk/Requests/Mpp/PatchMppProbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PatchMppProbeError](src/AlgovoiCoUk/Errors/PatchMppProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PostMppProbe(PostMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovery probe + operator-level paid resource.

No Authorization header → 402 + WWW-Authenticate: Payment challenge.
Authorization: Payment → verify on-chain → 200 receipt.

Payment goes to the AlgoVoi operator address (not a tenant). No DB
session needed — facilitator verifies on-chain; receipt is logged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.PostMppProbe(new PostMppProbeRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PostMppProbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostMppProbeRequest](src/AlgovoiCoUk/Requests/Mpp/PostMppProbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PostMppProbeError](src/AlgovoiCoUk/Errors/PostMppProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PutMppProbe(PutMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovery probe + operator-level paid resource.

No Authorization header → 402 + WWW-Authenticate: Payment challenge.
Authorization: Payment → verify on-chain → 200 receipt.

Payment goes to the AlgoVoi operator address (not a tenant). No DB
session needed — facilitator verifies on-chain; receipt is logged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mpp.PutMppProbe(new PutMppProbeRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PutMppProbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMppProbeRequest](src/AlgovoiCoUk/Requests/Mpp/PutMppProbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PutMppProbeError](src/AlgovoiCoUk/Errors/PutMppProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Payable

> Source: [Payable](src/AlgovoiCoUk/Api/Payable.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; NegotiateCapabilitiesPayV1NegotiateGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.NegotiateCapabilitiesPayV1NegotiateGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; NegotiatePayV1NegotiatePost(NegotiatePayV1NegotiatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.NegotiatePayV1NegotiatePost(new NegotiatePayV1NegotiatePostRequest
    {
        Body = new NegotiateRequest(),
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<NegotiatePayV1NegotiatePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NegotiatePayV1NegotiatePostRequest](src/AlgovoiCoUk/Requests/Payable/NegotiatePayV1NegotiatePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[NegotiatePayV1NegotiatePostError](src/AlgovoiCoUk/Errors/NegotiatePayV1NegotiatePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PayComplianceReceiptPayV1ComplianceReceiptPost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.PayComplianceReceiptPayV1ComplianceReceiptPost();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PayScreenUrlPayV1ScreenUrlPost(PayScreenUrlPayV1ScreenUrlPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.PayScreenUrlPayV1ScreenUrlPost(new PayScreenUrlPayV1ScreenUrlPostRequest
    {
        Body = new PayableUrlScreenRequest { Url = "some example string" },
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PayScreenUrlPayV1ScreenUrlPostError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PayScreenUrlPayV1ScreenUrlPostRequest](src/AlgovoiCoUk/Requests/Payable/PayScreenUrlPayV1ScreenUrlPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PayScreenUrlPayV1ScreenUrlPostError](src/AlgovoiCoUk/Errors/PayScreenUrlPayV1ScreenUrlPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PayVerifyReceiptPayV1VerifyReceiptPost(PayVerifyReceiptPayV1VerifyReceiptPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.PayVerifyReceiptPayV1VerifyReceiptPost(
        new PayVerifyReceiptPayV1VerifyReceiptPostRequest
        {
            Body = new PayableReceiptVerifyRequest { Jws = "some example string" },
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PayVerifyReceiptPayV1VerifyReceiptPostError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PayVerifyReceiptPayV1VerifyReceiptPostRequest](src/AlgovoiCoUk/Requests/Payable/PayVerifyReceiptPayV1VerifyReceiptPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PayVerifyReceiptPayV1VerifyReceiptPostError](src/AlgovoiCoUk/Errors/PayVerifyReceiptPayV1VerifyReceiptPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PayVerifyRfc9421PayV1VerifyRfc9421Post(PayVerifyRfc9421PayV1VerifyRfc9421PostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.PayVerifyRfc9421PayV1VerifyRfc9421Post(
        new PayVerifyRfc9421PayV1VerifyRfc9421PostRequest
        {
            Body = new PayableRfc9421VerifyRequest
            {
                Method = "some example string",
                Authority = "some example string",
                Path = "some example string",
                Headers = new Dictionary<string, string> { ["key"] = "some example string" },
                PublicKeyHex = "some example string",
            },
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PayVerifyRfc9421PayV1VerifyRfc9421PostError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PayVerifyRfc9421PayV1VerifyRfc9421PostRequest](src/AlgovoiCoUk/Requests/Payable/PayVerifyRfc9421PayV1VerifyRfc9421PostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PayVerifyRfc9421PayV1VerifyRfc9421PostError](src/AlgovoiCoUk/Errors/PayVerifyRfc9421PayV1VerifyRfc9421PostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; PayableIndexPayV1IndexGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.PayableIndexPayV1IndexGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ProbeCompliancePayV1ComplianceReceiptGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.ProbeCompliancePayV1ComplianceReceiptGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ProbeReceiptPayV1VerifyReceiptGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.ProbeReceiptPayV1VerifyReceiptGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ProbeRfc9421PayV1VerifyRfc9421Get(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.ProbeRfc9421PayV1VerifyRfc9421Get();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ProbeUrlScreenPayV1ScreenUrlGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payable.ProbeUrlScreenPayV1ScreenUrlGet();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PayableA2A

> Source: [PayableA2A](src/AlgovoiCoUk/Api/PayableA2A.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; A2AJsonrpcA2APost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PayableA2A.A2AJsonrpcA2APost();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PayableIdentity

> Source: [PayableIdentity](src/AlgovoiCoUk/Api/PayableIdentity.cs)

<details>
<summary><code>Task&lt;ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi&gt; VerifyReceiptPostV1ReceiptVerifyPost(VerifyReceiptPostV1ReceiptVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PayableIdentity.VerifyReceiptPostV1ReceiptVerifyPost(
        new VerifyReceiptPostV1ReceiptVerifyPostRequest
        {
            Body = new ReceiptVerifyRequest { Jws = "some example string" },
        });
    // TODO: Handle 'response' of type ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi
}
catch (ApiException<VerifyReceiptPostV1ReceiptVerifyPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyReceiptPostV1ReceiptVerifyPostRequest](src/AlgovoiCoUk/Requests/PayableIdentity/VerifyReceiptPostV1ReceiptVerifyPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi](src/AlgovoiCoUk/Models/ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[VerifyReceiptPostV1ReceiptVerifyPostError](src/AlgovoiCoUk/Errors/VerifyReceiptPostV1ReceiptVerifyPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PublicResource

> Source: [PublicResource](src/AlgovoiCoUk/Api/PublicResource.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; PublicResourceRTenantShortIdResourceIdGet(PublicResourceRTenantShortIdResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Public, tenant-scoped x402 resource endpoint. See module docstring.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PublicResource.PublicResourceRTenantShortIdResourceIdGet(
        new PublicResourceRTenantShortIdResourceIdGetRequest
        {
            TenantShortId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<PublicResourceRTenantShortIdResourceIdGetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicResourceRTenantShortIdResourceIdGetRequest](src/AlgovoiCoUk/Requests/PublicResource/PublicResourceRTenantShortIdResourceIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PublicResourceRTenantShortIdResourceIdGetError](src/AlgovoiCoUk/Errors/PublicResourceRTenantShortIdResourceIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Recurr

> Source: [Recurr](src/AlgovoiCoUk/Api/Recurr.cs)

<details>
<summary><code>Task&lt;ChallengeResponse&gt; ChallengeEndpointV1RecurrAuthChallengePost(ChallengeEndpointV1RecurrAuthChallengePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurr.ChallengeEndpointV1RecurrAuthChallengePost(
        new ChallengeEndpointV1RecurrAuthChallengePostRequest
        {
            Body = new ChallengeRequest { Chain = "some example string", WalletAddress = "some example string" },
        });
    // TODO: Handle 'response' of type ChallengeResponse
}
catch (ApiException<ChallengeEndpointV1RecurrAuthChallengePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ChallengeEndpointV1RecurrAuthChallengePostRequest](src/AlgovoiCoUk/Requests/Recurr/ChallengeEndpointV1RecurrAuthChallengePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ChallengeResponse](src/AlgovoiCoUk/Models/ChallengeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ChallengeEndpointV1RecurrAuthChallengePostError](src/AlgovoiCoUk/Errors/ChallengeEndpointV1RecurrAuthChallengePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SubscriptionInvoiceResponse&gt;&gt; MyInvoicesV1RecurrMeInvoicesGet(MyInvoicesV1RecurrMeInvoicesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurr.MyInvoicesV1RecurrMeInvoicesGet(new MyInvoicesV1RecurrMeInvoicesGetRequest());
    // TODO: Handle 'response' of type IReadOnlyList<SubscriptionInvoiceResponse>
}
catch (ApiException<MyInvoicesV1RecurrMeInvoicesGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MyInvoicesV1RecurrMeInvoicesGetRequest](src/AlgovoiCoUk/Requests/Recurr/MyInvoicesV1RecurrMeInvoicesGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SubscriptionInvoiceResponse](src/AlgovoiCoUk/Models/SubscriptionInvoiceResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MyInvoicesV1RecurrMeInvoicesGetError](src/AlgovoiCoUk/Errors/MyInvoicesV1RecurrMeInvoicesGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPost(MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurr.MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPost(
        new MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest](src/AlgovoiCoUk/Requests/Recurr/MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError](src/AlgovoiCoUk/Errors/MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubscriptionResponse&gt; MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGet(MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurr.MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGet(
        new MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest
        {
            SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type SubscriptionResponse
}
catch (ApiException<MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest](src/AlgovoiCoUk/Requests/Recurr/MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError](src/AlgovoiCoUk/Errors/MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SubscriptionResponse&gt;&gt; MySubscriptionsV1RecurrMeSubscriptionsGet(MySubscriptionsV1RecurrMeSubscriptionsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cross-tenant. Returns every subscription where the wallet matches a
customer row, regardless of which tenant owns that subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurr.MySubscriptionsV1RecurrMeSubscriptionsGet(
        new MySubscriptionsV1RecurrMeSubscriptionsGetRequest());
    // TODO: Handle 'response' of type IReadOnlyList<SubscriptionResponse>
}
catch (ApiException<MySubscriptionsV1RecurrMeSubscriptionsGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MySubscriptionsV1RecurrMeSubscriptionsGetRequest](src/AlgovoiCoUk/Requests/Recurr/MySubscriptionsV1RecurrMeSubscriptionsGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SubscriptionResponse](src/AlgovoiCoUk/Models/SubscriptionResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[MySubscriptionsV1RecurrMeSubscriptionsGetError](src/AlgovoiCoUk/Errors/MySubscriptionsV1RecurrMeSubscriptionsGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;VerifyResponse&gt; VerifyEndpointV1RecurrAuthVerifyPost(VerifyEndpointV1RecurrAuthVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurr.VerifyEndpointV1RecurrAuthVerifyPost(
        new VerifyEndpointV1RecurrAuthVerifyPostRequest
        {
            Body = new VerifyRequest { Nonce = "some example string", Signature = "some example string" },
        });
    // TODO: Handle 'response' of type VerifyResponse
}
catch (ApiException<VerifyEndpointV1RecurrAuthVerifyPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyEndpointV1RecurrAuthVerifyPostRequest](src/AlgovoiCoUk/Requests/Recurr/VerifyEndpointV1RecurrAuthVerifyPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[VerifyResponse](src/AlgovoiCoUk/Models/VerifyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[VerifyEndpointV1RecurrAuthVerifyPostError](src/AlgovoiCoUk/Errors/VerifyEndpointV1RecurrAuthVerifyPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RecurrPublic

> Source: [RecurrPublic](src/AlgovoiCoUk/Api/RecurrPublic.cs)

<details>
<summary><code>Task&lt;string&gt; PortalPageRecurrPortalGet(PortalPageRecurrPortalGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tenant-agnostic customer portal — connect wallet, see all subscriptions
across every merchant who has billed that wallet.

Embeds zero JS framework. Wallets:
- EVM (Base, Tempo, ...): MetaMask injected provider + EIP-191 personal_sign
- Solana: window.solana (Phantom)
- Algorand / VOI: Pera, Defly, Lute (signData with "MX" prefix)
- Stellar: Stellar Wallets Kit (Freighter, Albedo, xBull, Lobstr, Hana, Rabet)
- Hedera: Hedera Wallet Connect (HashPack, Blade, Kabila) via Reown

Security: pre-sale Comet third-pass review (2026-05-07, Task A) caught
that the previous `replace('"', "")` sanitisation of the `chain` query
parameter was insufficient — single quotes and semicolons fell through
into a JS string literal under the legacy 'unsafe-inline' CSP applied
to /recurr/portal, enabling reflected XSS via `?chain='; alert(1);//`.
Replaced with a strict allowlist. The `wc_pid` reflection is also
tightened to a 32-char-hex regex even though it sources from settings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecurrPublic.PortalPageRecurrPortalGet(new PortalPageRecurrPortalGetRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<PortalPageRecurrPortalGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PortalPageRecurrPortalGetRequest](src/AlgovoiCoUk/Requests/RecurrPublic/PortalPageRecurrPortalGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PortalPageRecurrPortalGetError](src/AlgovoiCoUk/Errors/PortalPageRecurrPortalGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; PublicCancelCommitRecurrCancelCancelSecretPost(PublicCancelCommitRecurrCancelCancelSecretPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecurrPublic.PublicCancelCommitRecurrCancelCancelSecretPost(
        new PublicCancelCommitRecurrCancelCancelSecretPostRequest { CancelSecret = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<PublicCancelCommitRecurrCancelCancelSecretPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicCancelCommitRecurrCancelCancelSecretPostRequest](src/AlgovoiCoUk/Requests/RecurrPublic/PublicCancelCommitRecurrCancelCancelSecretPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PublicCancelCommitRecurrCancelCancelSecretPostError](src/AlgovoiCoUk/Errors/PublicCancelCommitRecurrCancelCancelSecretPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; PublicCancelPageRecurrCancelCancelSecretGet(PublicCancelPageRecurrCancelCancelSecretGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecurrPublic.PublicCancelPageRecurrCancelCancelSecretGet(
        new PublicCancelPageRecurrCancelCancelSecretGetRequest { CancelSecret = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<PublicCancelPageRecurrCancelCancelSecretGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublicCancelPageRecurrCancelCancelSecretGetRequest](src/AlgovoiCoUk/Requests/RecurrPublic/PublicCancelPageRecurrCancelCancelSecretGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PublicCancelPageRecurrCancelCancelSecretGetError](src/AlgovoiCoUk/Errors/PublicCancelPageRecurrCancelCancelSecretGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Recurring

> Source: [Recurring](src/AlgovoiCoUk/Api/Recurring.cs)

<details>
<summary><code>Task&lt;AuthorityResponse&gt; ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPost(ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Mark an authority active after on-chain landing.

The tenant calls this once they (or the AlgoVoi widget) has confirmed
the customer's signed transaction group landed on-chain. ``on_chain_address``
carries the chain-specific identifier (e.g. ``app:``).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPost(
        new ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest
        {
            AuthorityId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            Body = new AuthorityConfirmRequest { OnChainAddress = "some example string" },
        });
    // TODO: Handle 'response' of type AuthorityResponse
}
catch (ApiException<ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest](src/AlgovoiCoUk/Requests/Recurring/ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorityResponse](src/AlgovoiCoUk/Models/AuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError](src/AlgovoiCoUk/Errors/ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorityCreateResponse&gt; CreateAuthorityEndpointV1RecurringAuthoritiesPost(CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Tier 2 standing authority for an existing subscription.

Returns the server-recorded authority (status='pending') plus the
chain-specific payload the customer's wallet signs to land the
on-chain authorisation. The AlgoVoi widget consumes the payload;
the customer signs the 6-action atomic group; AlgoVoi confirms the
landing and a separate POST /confirm transitions to 'active'.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.CreateAuthorityEndpointV1RecurringAuthoritiesPost(
        new CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest
        {
            Body = new AuthorityCreate
            {
                SubscriptionId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
                Chain = "some example string",
                CustomerWalletAddress = "some example string",
                CapAmountMinor = 1,
                CapPeriodSeconds = 1,
                PerCycleAmountMinor = 1,
            },
        });
    // TODO: Handle 'response' of type AuthorityCreateResponse
}
catch (ApiException<CreateAuthorityEndpointV1RecurringAuthoritiesPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest](src/AlgovoiCoUk/Requests/Recurring/CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorityCreateResponse](src/AlgovoiCoUk/Models/AuthorityCreateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[CreateAuthorityEndpointV1RecurringAuthoritiesPostError](src/AlgovoiCoUk/Errors/CreateAuthorityEndpointV1RecurringAuthoritiesPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorityResponse&gt; GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGet(GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGet(
        new GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest
        {
            AuthorityId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type AuthorityResponse
}
catch (ApiException<GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest](src/AlgovoiCoUk/Requests/Recurring/GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorityResponse](src/AlgovoiCoUk/Models/AuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError](src/AlgovoiCoUk/Errors/GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;AuthorityResponse&gt;&gt; ListAuthoritiesEndpointV1RecurringAuthoritiesGet(ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.ListAuthoritiesEndpointV1RecurringAuthoritiesGet(
        new ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest());
    // TODO: Handle 'response' of type IReadOnlyList<AuthorityResponse>
}
catch (ApiException<ListAuthoritiesEndpointV1RecurringAuthoritiesGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest](src/AlgovoiCoUk/Requests/Recurring/ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[AuthorityResponse](src/AlgovoiCoUk/Models/AuthorityResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ListAuthoritiesEndpointV1RecurringAuthoritiesGetError](src/AlgovoiCoUk/Errors/ListAuthoritiesEndpointV1RecurringAuthoritiesGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorityResponse&gt; ManualPullEndpointV1RecurringPullsPost(ManualPullEndpointV1RecurringPullsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Manually request a pull cycle. Returns the (unchanged) authority record.

The actual chain-side pull submission is performed by the Sprint 1.5c
cycle reaper (which this endpoint signals via setting
``next_cycle_due_at = now``). For 1.5b this endpoint validates the
request shape and updates next_cycle_due_at; the reaper picks up
on its next sweep.

202 Accepted — the pull will execute on the reaper's next tick, not
synchronously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.ManualPullEndpointV1RecurringPullsPost(
        new ManualPullEndpointV1RecurringPullsPostRequest
        {
            Body = new PullCreate { AuthorityId = Guid.Parse("00000000-0000-0000-0000-000000000000"), AmountMinor = 1 },
        });
    // TODO: Handle 'response' of type AuthorityResponse
}
catch (ApiException<ManualPullEndpointV1RecurringPullsPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ManualPullEndpointV1RecurringPullsPostRequest](src/AlgovoiCoUk/Requests/Recurring/ManualPullEndpointV1RecurringPullsPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorityResponse](src/AlgovoiCoUk/Models/AuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ManualPullEndpointV1RecurringPullsPostError](src/AlgovoiCoUk/Errors/ManualPullEndpointV1RecurringPullsPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorityResponse&gt; PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePost(PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePost(
        new PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest
        {
            AuthorityId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type AuthorityResponse
}
catch (ApiException<PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest](src/AlgovoiCoUk/Requests/Recurring/PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorityResponse](src/AlgovoiCoUk/Models/AuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError](src/AlgovoiCoUk/Errors/PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorityResponse&gt; ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePost(ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePost(
        new ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest
        {
            AuthorityId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            Body = new AuthorityResumeRequest(),
        });
    // TODO: Handle 'response' of type AuthorityResponse
}
catch (ApiException<ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest](src/AlgovoiCoUk/Requests/Recurring/ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorityResponse](src/AlgovoiCoUk/Models/AuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError](src/AlgovoiCoUk/Errors/ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorityResponse&gt; RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePost(RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recurring.RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePost(
        new RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest
        {
            AuthorityId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        });
    // TODO: Handle 'response' of type AuthorityResponse
}
catch (ApiException<RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest](src/AlgovoiCoUk/Requests/Recurring/RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorityResponse](src/AlgovoiCoUk/Models/AuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError](src/AlgovoiCoUk/Errors/RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RecurringContracts

> Source: [RecurringContracts](src/AlgovoiCoUk/Api/RecurringContracts.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAlgorandSpendingCapVaultV1V1RecurringContractsAlgorandSpendingCapVaultV1Get(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the compiled approval + clear TEAL programs for the hosted-auth
page to construct and sign the vault-deploy ApplicationCreate transaction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecurringContracts.GetAlgorandSpendingCapVaultV1V1RecurringContractsAlgorandSpendingCapVaultV1Get();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AlgovoiCoUk/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RecurringHostedAuth

> Source: [RecurringHostedAuth](src/AlgovoiCoUk/Api/RecurringHostedAuth.cs)

<details>
<summary><code>Task&lt;HostedAuthConfirmResponse&gt; ConfirmTokenV1RecurringAuthTokenConfirmPost(ConfirmTokenV1RecurringAuthTokenConfirmPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Called by recurr.algovoi.co.uk after the customer's wallet has signed and the on-chain transaction has landed. Fires a sanctions screen on the wallet address (pre-activation gate) and writes authority_signed + authority_confirmed audit-chain events. Idempotent: re-confirms with the same on_chain_address return 200 with the existing row; mismatched address returns 409.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecurringHostedAuth.ConfirmTokenV1RecurringAuthTokenConfirmPost(
        new ConfirmTokenV1RecurringAuthTokenConfirmPostRequest
        {
            Token = "some example string",
            Body = new HostedAuthConfirmRequest { OnChainAddress = "some example string" },
        });
    // TODO: Handle 'response' of type HostedAuthConfirmResponse
}
catch (ApiException<ConfirmTokenV1RecurringAuthTokenConfirmPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmTokenV1RecurringAuthTokenConfirmPostRequest](src/AlgovoiCoUk/Requests/RecurringHostedAuth/ConfirmTokenV1RecurringAuthTokenConfirmPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HostedAuthConfirmResponse](src/AlgovoiCoUk/Models/HostedAuthConfirmResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ConfirmTokenV1RecurringAuthTokenConfirmPostError](src/AlgovoiCoUk/Errors/ConfirmTokenV1RecurringAuthTokenConfirmPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;HostedAuthResolveResponse&gt; ResolveTokenV1RecurringAuthTokenGet(ResolveTokenV1RecurringAuthTokenGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Public endpoint consumed by recurr.algovoi.co.uk to render the Authority Summary Card. Returns 410 Gone in constant time for any not-found / expired / consumed token to prevent enumeration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecurringHostedAuth.ResolveTokenV1RecurringAuthTokenGet(
        new ResolveTokenV1RecurringAuthTokenGetRequest { Token = "some example string" });
    // TODO: Handle 'response' of type HostedAuthResolveResponse
}
catch (ApiException<ResolveTokenV1RecurringAuthTokenGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResolveTokenV1RecurringAuthTokenGetRequest](src/AlgovoiCoUk/Requests/RecurringHostedAuth/ResolveTokenV1RecurringAuthTokenGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HostedAuthResolveResponse](src/AlgovoiCoUk/Models/HostedAuthResolveResponse.cs)</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[ResolveTokenV1RecurringAuthTokenGetError](src/AlgovoiCoUk/Errors/ResolveTokenV1RecurringAuthTokenGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SuiteStore

> Source: [SuiteStore](src/AlgovoiCoUk/Api/SuiteStore.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; SuiteStoreActivateSuiteStoreOrderTokenActivatePost(SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Bind a paid Agent Mesh entitlement to its holder's agent DIDs and mint the licence.

The mesh settles only for a PARTY to a transaction, so the licence must name its holder. We
cannot know that at checkout, hence this step.

Binding is near-permanent by design. Same DIDs => idempotent (re-fetch your licence). Different
DIDs => a rebind, allowed only once every REBIND_COOLDOWN (see the constant): rare enough that no
one can rebind per-counterparty to run a rail, frequent enough to rescue a lost key. A rebind
re-mints the licence bound to the new DIDs under a fresh fulfilment ref and supersedes the old
one in our records. The old licence is offline-verifiable, so this cannot claw back a *stolen*
key already in another party's hands — it restores control after a genuine loss.

The read-then-write runs under SELECT … FOR UPDATE. Without that row lock two concurrent
activations could both observe "not yet bound" and both mint, quietly defeating the whole
control (a TOCTOU race). The lock is load-bearing security, not an optimisation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SuiteStore.SuiteStoreActivateSuiteStoreOrderTokenActivatePost(
        new SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest
        {
            Token = "some example string",
            Body = new ActivateBody { AgentDids = ["some example string"] },
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<SuiteStoreActivateSuiteStoreOrderTokenActivatePostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest](src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SuiteStoreActivateSuiteStoreOrderTokenActivatePostError](src/AlgovoiCoUk/Errors/SuiteStoreActivateSuiteStoreOrderTokenActivatePostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; SuiteStoreCheckoutSuiteStoreCheckoutPost(SuiteStoreCheckoutSuiteStoreCheckoutPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a hosted-checkout payment link + a pending order keyed by the link token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SuiteStore.SuiteStoreCheckoutSuiteStoreCheckoutPost(
        new SuiteStoreCheckoutSuiteStoreCheckoutPostRequest
        {
            Body = new CheckoutBody { Package = "some example string", Email = "some example string" },
        });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<SuiteStoreCheckoutSuiteStoreCheckoutPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuiteStoreCheckoutSuiteStoreCheckoutPostRequest](src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreCheckoutSuiteStoreCheckoutPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SuiteStoreCheckoutSuiteStoreCheckoutPostError](src/AlgovoiCoUk/Errors/SuiteStoreCheckoutSuiteStoreCheckoutPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGet(SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SuiteStore.SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGet(
        new SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest { Token = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest](src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError](src/AlgovoiCoUk/Errors/SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; SuiteStoreSettledSuiteStoreSettledPost(SuiteStoreSettledSuiteStoreSettledPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Inbound settlement webhook. Verify HMAC → fulfil → cache + email. Idempotent.

Returns 200 once fulfilled (or already fulfilled / not-a-suite-order); 5xx on fulfilment failure
so the outbound dispatcher redelivers with backoff.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SuiteStore.SuiteStoreSettledSuiteStoreSettledPost(
        new SuiteStoreSettledSuiteStoreSettledPostRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<SuiteStoreSettledSuiteStoreSettledPostError> ex)
{
    if (ex.Error.TryGetHttpValidationError(out var error))
    {
        // TODO: Handle 'error' of type HttpValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuiteStoreSettledSuiteStoreSettledPostRequest](src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreSettledSuiteStoreSettledPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[SuiteStoreSettledSuiteStoreSettledPostError](src/AlgovoiCoUk/Errors/SuiteStoreSettledSuiteStoreSettledPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## X402Protected

> Source: [X402Protected](src/AlgovoiCoUk/Api/X402Protected.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; GetProtectedResourceProtectedResourceIdGet(GetProtectedResourceProtectedResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

x402-compliant protected resource endpoint.

Accepts payment proof via either header (compatible with both specs):
- X-PAYMENT (gateway spec)
- PAYMENT-SIGNATURE (coinbase/x402 spec, used by AlgoVoi extension)

- No payment header → HTTP 402 + PAYMENT-REQUIRED header
- Payment header → verify on-chain → HTTP 200 + body

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.X402Protected.GetProtectedResourceProtectedResourceIdGet(
        new GetProtectedResourceProtectedResourceIdGetRequest { ResourceId = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<GetProtectedResourceProtectedResourceIdGetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProtectedResourceProtectedResourceIdGetRequest](src/AlgovoiCoUk/Requests/X402Protected/GetProtectedResourceProtectedResourceIdGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/AlgovoiCoUk/Core/Exceptions/ApiException.cs)&lt;[GetProtectedResourceProtectedResourceIdGetError](src/AlgovoiCoUk/Errors/GetProtectedResourceProtectedResourceIdGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

