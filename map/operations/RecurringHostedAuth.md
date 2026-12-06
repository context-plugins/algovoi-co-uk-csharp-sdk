<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecurringHostedAuth — operations

Accessor: `client.RecurringHostedAuth` · Source: `src/AlgovoiCoUk/Api/RecurringHostedAuth.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ConfirmTokenV1RecurringAuthTokenConfirmPost

- **Signature**: `ConfirmTokenV1RecurringAuthTokenConfirmPost(ConfirmTokenV1RecurringAuthTokenConfirmPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `Body`
- **Returns**: `HostedAuthConfirmResponse`
- **Error**: `ApiException<ConfirmTokenV1RecurringAuthTokenConfirmPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmTokenV1RecurringAuthTokenConfirmPostRequest` | `src/AlgovoiCoUk/Requests/RecurringHostedAuth/ConfirmTokenV1RecurringAuthTokenConfirmPostRequest.cs` |
| `IdempotencyKey` | `src/AlgovoiCoUk/Models/AnyOf/IdempotencyKey.cs` |
| `HostedAuthConfirmRequest` | `src/AlgovoiCoUk/Models/HostedAuthConfirmRequest.cs` |
| `HostedAuthConfirmResponse` | `src/AlgovoiCoUk/Models/HostedAuthConfirmResponse.cs` |
| `ConfirmTokenV1RecurringAuthTokenConfirmPostError` | `src/AlgovoiCoUk/Errors/ConfirmTokenV1RecurringAuthTokenConfirmPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ResolveTokenV1RecurringAuthTokenGet

- **Signature**: `ResolveTokenV1RecurringAuthTokenGet(ResolveTokenV1RecurringAuthTokenGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `HostedAuthResolveResponse`
- **Error**: `ApiException<ResolveTokenV1RecurringAuthTokenGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResolveTokenV1RecurringAuthTokenGetRequest` | `src/AlgovoiCoUk/Requests/RecurringHostedAuth/ResolveTokenV1RecurringAuthTokenGetRequest.cs` |
| `HostedAuthResolveResponse` | `src/AlgovoiCoUk/Models/HostedAuthResolveResponse.cs` |
| `ResolveTokenV1RecurringAuthTokenGetError` | `src/AlgovoiCoUk/Errors/ResolveTokenV1RecurringAuthTokenGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

