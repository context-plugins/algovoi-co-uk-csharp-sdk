<!-- Generated file — do not edit; regenerated with the SDK. -->

# A2A — operations

Accessor: `client.A2A` · Source: `src/AlgovoiCoUk/Api/A2A.cs` · 16 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### A2AA2APost

- **Signature**: `A2AA2APost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### A2AGibberlinkA2AGibberlinkPost

- **Signature**: `A2AGibberlinkA2AGibberlinkPost(A2AGibberlinkA2AGibberlinkPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<A2AGibberlinkA2AGibberlinkPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `A2AGibberlinkA2AGibberlinkPostRequest` | `src/AlgovoiCoUk/Requests/A2A/A2AGibberlinkA2AGibberlinkPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `A2AGibberlinkA2AGibberlinkPostError` | `src/AlgovoiCoUk/Errors/A2AGibberlinkA2AGibberlinkPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### A2AHintA2AGet

- **Signature**: `A2AHintA2AGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### A2AJsonrpcA2AJsonrpcPost

- **Signature**: `A2AJsonrpcA2AJsonrpcPost(A2AJsonrpcA2AJsonrpcPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<A2AJsonrpcA2AJsonrpcPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `A2AJsonrpcA2AJsonrpcPostRequest` | `src/AlgovoiCoUk/Requests/A2A/A2AJsonrpcA2AJsonrpcPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `A2AJsonrpcA2AJsonrpcPostError` | `src/AlgovoiCoUk/Errors/A2AJsonrpcA2AJsonrpcPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CancelTaskTasksTaskIdCancelPost

- **Signature**: `CancelTaskTasksTaskIdCancelPost(CancelTaskTasksTaskIdCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CancelTaskTasksTaskIdCancelPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelTaskTasksTaskIdCancelPostRequest` | `src/AlgovoiCoUk/Requests/A2A/CancelTaskTasksTaskIdCancelPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `CancelTaskTasksTaskIdCancelPostError` | `src/AlgovoiCoUk/Errors/CancelTaskTasksTaskIdCancelPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### DeleteTasksByTaskIdPushNotificationConfigsByConfigId

- **Signature**: `DeleteTasksByTaskIdPushNotificationConfigsByConfigId(DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `ConfigId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest` | `src/AlgovoiCoUk/Requests/A2A/DeleteTasksByTaskIdPushNotificationConfigsByConfigIdRequest.cs` |
| `ConfigId` | `src/AlgovoiCoUk/Models/AnyOf/ConfigId.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError` | `src/AlgovoiCoUk/Errors/DeleteTasksByTaskIdPushNotificationConfigsByConfigIdError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ExtendedAgentCardExtendedAgentCardGet

- **Signature**: `ExtendedAgentCardExtendedAgentCardGet(ExtendedAgentCardExtendedAgentCardGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<ExtendedAgentCardExtendedAgentCardGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtendedAgentCardExtendedAgentCardGetRequest` | `src/AlgovoiCoUk/Requests/A2A/ExtendedAgentCardExtendedAgentCardGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `ExtendedAgentCardExtendedAgentCardGetError` | `src/AlgovoiCoUk/Errors/ExtendedAgentCardExtendedAgentCardGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### GetTaskTasksTaskIdGet

- **Signature**: `GetTaskTasksTaskIdGet(GetTaskTasksTaskIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<GetTaskTasksTaskIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskTasksTaskIdGetRequest` | `src/AlgovoiCoUk/Requests/A2A/GetTaskTasksTaskIdGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `GetTaskTasksTaskIdGetError` | `src/AlgovoiCoUk/Errors/GetTaskTasksTaskIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### GetTasksByTaskIdPushNotificationConfigs

- **Signature**: `GetTasksByTaskIdPushNotificationConfigs(GetTasksByTaskIdPushNotificationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Query params (wire ← C#)**: `config_id` ← `ConfigId`, `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<GetTasksByTaskIdPushNotificationConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTasksByTaskIdPushNotificationConfigsRequest` | `src/AlgovoiCoUk/Requests/A2A/GetTasksByTaskIdPushNotificationConfigsRequest.cs` |
| `ConfigId` | `src/AlgovoiCoUk/Models/AnyOf/ConfigId.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `GetTasksByTaskIdPushNotificationConfigsError` | `src/AlgovoiCoUk/Errors/GetTasksByTaskIdPushNotificationConfigsError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### HeadExtScopedAuthorizationReceiptsV1

- **Signature**: `HeadExtScopedAuthorizationReceiptsV1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

### ListTasksTasksGet

- **Signature**: `ListTasksTasksGet(ListTasksTasksGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<ListTasksTasksGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTasksTasksGetRequest` | `src/AlgovoiCoUk/Requests/A2A/ListTasksTasksGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `ListTasksTasksGetError` | `src/AlgovoiCoUk/Errors/ListTasksTasksGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MessageStreamMessageStreamPost

- **Signature**: `MessageStreamMessageStreamPost(MessageStreamMessageStreamPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<MessageStreamMessageStreamPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MessageStreamMessageStreamPostRequest` | `src/AlgovoiCoUk/Requests/A2A/MessageStreamMessageStreamPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `MessageStreamMessageStreamPostError` | `src/AlgovoiCoUk/Errors/MessageStreamMessageStreamPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGet

- **Signature**: `PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGet(PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `ConfigId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest` | `src/AlgovoiCoUk/Requests/A2A/PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest.cs` |
| `ConfigId` | `src/AlgovoiCoUk/Models/AnyOf/ConfigId.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError` | `src/AlgovoiCoUk/Errors/PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PushNotificationConfigTasksTaskIdPushNotificationConfigsPost

- **Signature**: `PushNotificationConfigTasksTaskIdPushNotificationConfigsPost(PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Query params (wire ← C#)**: `config_id` ← `ConfigId`, `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest` | `src/AlgovoiCoUk/Requests/A2A/PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest.cs` |
| `ConfigId` | `src/AlgovoiCoUk/Models/AnyOf/ConfigId.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError` | `src/AlgovoiCoUk/Errors/PushNotificationConfigTasksTaskIdPushNotificationConfigsPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ScopedAuthReceiptsProfileExtScopedAuthorizationReceiptsV1Head

- **Signature**: `ScopedAuthReceiptsProfileExtScopedAuthorizationReceiptsV1Head(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### SendMessageMessageSendPost

- **Signature**: `SendMessageMessageSendPost(SendMessageMessageSendPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<SendMessageMessageSendPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendMessageMessageSendPostRequest` | `src/AlgovoiCoUk/Requests/A2A/SendMessageMessageSendPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SendMessageRequest` | `src/AlgovoiCoUk/Models/SendMessageRequest.cs` |
| `SendMessageMessageSendPostError` | `src/AlgovoiCoUk/Errors/SendMessageMessageSendPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

