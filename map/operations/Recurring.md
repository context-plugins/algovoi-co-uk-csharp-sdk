<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recurring — operations

Accessor: `client.Recurring` · Source: `src/AlgovoiCoUk/Api/Recurring.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPost

- **Signature**: `ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPost(ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorityId`, `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `AuthorityResponse`
- **Error**: `ApiException<ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest` | `src/AlgovoiCoUk/Requests/Recurring/ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `AuthorityConfirmRequest` | `src/AlgovoiCoUk/Models/AuthorityConfirmRequest.cs` |
| `AuthorityResponse` | `src/AlgovoiCoUk/Models/AuthorityResponse.cs` |
| `ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError` | `src/AlgovoiCoUk/Errors/ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CreateAuthorityEndpointV1RecurringAuthoritiesPost

- **Signature**: `CreateAuthorityEndpointV1RecurringAuthoritiesPost(CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `AuthorityCreateResponse`
- **Error**: `ApiException<CreateAuthorityEndpointV1RecurringAuthoritiesPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest` | `src/AlgovoiCoUk/Requests/Recurring/CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `AuthorityCreate` | `src/AlgovoiCoUk/Models/AuthorityCreate.cs` |
| `AuthorityCreateResponse` | `src/AlgovoiCoUk/Models/AuthorityCreateResponse.cs` |
| `CreateAuthorityEndpointV1RecurringAuthoritiesPostError` | `src/AlgovoiCoUk/Errors/CreateAuthorityEndpointV1RecurringAuthoritiesPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGet

- **Signature**: `GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGet(GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorityId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `AuthorityResponse`
- **Error**: `ApiException<GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest` | `src/AlgovoiCoUk/Requests/Recurring/GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `AuthorityResponse` | `src/AlgovoiCoUk/Models/AuthorityResponse.cs` |
| `GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError` | `src/AlgovoiCoUk/Errors/GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ListAuthoritiesEndpointV1RecurringAuthoritiesGet

- **Signature**: `ListAuthoritiesEndpointV1RecurringAuthoritiesGet(ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `subscription_id` ← `SubscriptionId`, `status` ← `Status`, `limit` ← `Limit`, `offset` ← `Offset`, `tenant_id` ← `TenantId`
- **Returns**: `IReadOnlyList<AuthorityResponse>`
- **Error**: `ApiException<ListAuthoritiesEndpointV1RecurringAuthoritiesGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest` | `src/AlgovoiCoUk/Requests/Recurring/ListAuthoritiesEndpointV1RecurringAuthoritiesGetRequest.cs` |
| `SubscriptionId` | `src/AlgovoiCoUk/Models/AnyOf/SubscriptionId.cs` |
| `StatusMySubscriptionsV1RecurrMeSubscriptionsGet` | `src/AlgovoiCoUk/Models/AnyOf/StatusMySubscriptionsV1RecurrMeSubscriptionsGet.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `AuthorityResponse` | `src/AlgovoiCoUk/Models/AuthorityResponse.cs` |
| `ListAuthoritiesEndpointV1RecurringAuthoritiesGetError` | `src/AlgovoiCoUk/Errors/ListAuthoritiesEndpointV1RecurringAuthoritiesGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ManualPullEndpointV1RecurringPullsPost

- **Signature**: `ManualPullEndpointV1RecurringPullsPost(ManualPullEndpointV1RecurringPullsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `AuthorityResponse`
- **Error**: `ApiException<ManualPullEndpointV1RecurringPullsPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ManualPullEndpointV1RecurringPullsPostRequest` | `src/AlgovoiCoUk/Requests/Recurring/ManualPullEndpointV1RecurringPullsPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `PullCreate` | `src/AlgovoiCoUk/Models/PullCreate.cs` |
| `AuthorityResponse` | `src/AlgovoiCoUk/Models/AuthorityResponse.cs` |
| `ManualPullEndpointV1RecurringPullsPostError` | `src/AlgovoiCoUk/Errors/ManualPullEndpointV1RecurringPullsPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePost

- **Signature**: `PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePost(PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorityId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `AuthorityResponse`
- **Error**: `ApiException<PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest` | `src/AlgovoiCoUk/Requests/Recurring/PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `AuthorityResponse` | `src/AlgovoiCoUk/Models/AuthorityResponse.cs` |
| `PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError` | `src/AlgovoiCoUk/Errors/PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePost

- **Signature**: `ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePost(ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorityId`, `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `AuthorityResponse`
- **Error**: `ApiException<ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest` | `src/AlgovoiCoUk/Requests/Recurring/ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `AuthorityResumeRequest` | `src/AlgovoiCoUk/Models/AuthorityResumeRequest.cs` |
| `AuthorityResponse` | `src/AlgovoiCoUk/Models/AuthorityResponse.cs` |
| `ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError` | `src/AlgovoiCoUk/Errors/ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePost

- **Signature**: `RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePost(RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorityId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `AuthorityResponse`
- **Error**: `ApiException<RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest` | `src/AlgovoiCoUk/Requests/Recurring/RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `AuthorityResponse` | `src/AlgovoiCoUk/Models/AuthorityResponse.cs` |
| `RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError` | `src/AlgovoiCoUk/Errors/RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

