<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscriptions — operations

Accessor: `client.Subscriptions` · Source: `src/AlgovoiCoUk/Api/Subscriptions.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPost

- **Signature**: `CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPost(CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `Body` | `src/AlgovoiCoUk/Models/AnyOf/Body.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError` | `src/AlgovoiCoUk/Errors/CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CreateSubscriptionEndpointV1SubscriptionsPost

- **Signature**: `CreateSubscriptionEndpointV1SubscriptionsPost(CreateSubscriptionEndpointV1SubscriptionsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<CreateSubscriptionEndpointV1SubscriptionsPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionEndpointV1SubscriptionsPostRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/CreateSubscriptionEndpointV1SubscriptionsPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionCreate` | `src/AlgovoiCoUk/Models/SubscriptionCreate.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `CreateSubscriptionEndpointV1SubscriptionsPostError` | `src/AlgovoiCoUk/Errors/CreateSubscriptionEndpointV1SubscriptionsPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGet

- **Signature**: `GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGet(GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError` | `src/AlgovoiCoUk/Errors/GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGet

- **Signature**: `ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGet(ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `tenant_id` ← `TenantId`
- **Returns**: `IReadOnlyList<SubscriptionInvoiceResponse>`
- **Error**: `ApiException<ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionInvoiceResponse` | `src/AlgovoiCoUk/Models/SubscriptionInvoiceResponse.cs` |
| `ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError` | `src/AlgovoiCoUk/Errors/ListSubscriptionInvoicesEndpointV1SubscriptionsSubscriptionIdInvoicesGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ListSubscriptionsEndpointV1SubscriptionsGet

- **Signature**: `ListSubscriptionsEndpointV1SubscriptionsGet(ListSubscriptionsEndpointV1SubscriptionsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `limit` ← `Limit`, `offset` ← `Offset`, `tenant_id` ← `TenantId`
- **Returns**: `IReadOnlyList<SubscriptionResponse>`
- **Error**: `ApiException<ListSubscriptionsEndpointV1SubscriptionsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionsEndpointV1SubscriptionsGetRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/ListSubscriptionsEndpointV1SubscriptionsGetRequest.cs` |
| `StatusMySubscriptionsV1RecurrMeSubscriptionsGet` | `src/AlgovoiCoUk/Models/AnyOf/StatusMySubscriptionsV1RecurrMeSubscriptionsGet.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `ListSubscriptionsEndpointV1SubscriptionsGetError` | `src/AlgovoiCoUk/Errors/ListSubscriptionsEndpointV1SubscriptionsGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePost

- **Signature**: `PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePost(PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError` | `src/AlgovoiCoUk/Errors/PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePost

- **Signature**: `ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePost(ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError` | `src/AlgovoiCoUk/Errors/ResumeSubscriptionEndpointV1SubscriptionsSubscriptionIdResumePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatch

- **Signature**: `UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatch(UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest` | `src/AlgovoiCoUk/Requests/Subscriptions/UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionUpdate` | `src/AlgovoiCoUk/Models/SubscriptionUpdate.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError` | `src/AlgovoiCoUk/Errors/UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

