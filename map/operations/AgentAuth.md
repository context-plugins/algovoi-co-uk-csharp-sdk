<!-- Generated file — do not edit; regenerated with the SDK. -->

# AgentAuth — operations

Accessor: `client.AgentAuth` · Source: `src/AlgovoiCoUk/Api/AgentAuth.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExchangeAtbCertAuthTokenPost

- **Signature**: `ExchangeAtbCertAuthTokenPost(ExchangeAtbCertAuthTokenPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `TokenResponse`
- **Error**: `ApiException<ExchangeAtbCertAuthTokenPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExchangeAtbCertAuthTokenPostRequest` | `src/AlgovoiCoUk/Requests/AgentAuth/ExchangeAtbCertAuthTokenPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `TokenRequest` | `src/AlgovoiCoUk/Models/TokenRequest.cs` |
| `TokenResponse` | `src/AlgovoiCoUk/Models/TokenResponse.cs` |
| `ExchangeAtbCertAuthTokenPostError` | `src/AlgovoiCoUk/Errors/ExchangeAtbCertAuthTokenPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### SessionStatusAuthTokenStatusGet

- **Signature**: `SessionStatusAuthTokenStatusGet(SessionStatusAuthTokenStatusGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SessionStatusResponse`
- **Error**: `ApiException<SessionStatusAuthTokenStatusGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SessionStatusAuthTokenStatusGetRequest` | `src/AlgovoiCoUk/Requests/AgentAuth/SessionStatusAuthTokenStatusGetRequest.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SessionStatusResponse` | `src/AlgovoiCoUk/Models/SessionStatusResponse.cs` |
| `SessionStatusAuthTokenStatusGetError` | `src/AlgovoiCoUk/Errors/SessionStatusAuthTokenStatusGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

