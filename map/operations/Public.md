<!-- Generated file — do not edit; regenerated with the SDK. -->

# Public — operations

Accessor: `client.Public` · Source: `src/AlgovoiCoUk/Api/Public.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PublicCancelCommitSubscriptionCancelSecretCancelPost

- **Signature**: `PublicCancelCommitSubscriptionCancelSecretCancelPost(PublicCancelCommitSubscriptionCancelSecretCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CancelSecret`
- **Returns**: `string`
- **Error**: `ApiException<PublicCancelCommitSubscriptionCancelSecretCancelPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublicCancelCommitSubscriptionCancelSecretCancelPostRequest` | `src/AlgovoiCoUk/Requests/Public/PublicCancelCommitSubscriptionCancelSecretCancelPostRequest.cs` |
| `PublicCancelCommitSubscriptionCancelSecretCancelPostError` | `src/AlgovoiCoUk/Errors/PublicCancelCommitSubscriptionCancelSecretCancelPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PublicCancelPageSubscriptionCancelSecretCancelGet

- **Signature**: `PublicCancelPageSubscriptionCancelSecretCancelGet(PublicCancelPageSubscriptionCancelSecretCancelGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CancelSecret`
- **Returns**: `string`
- **Error**: `ApiException<PublicCancelPageSubscriptionCancelSecretCancelGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublicCancelPageSubscriptionCancelSecretCancelGetRequest` | `src/AlgovoiCoUk/Requests/Public/PublicCancelPageSubscriptionCancelSecretCancelGetRequest.cs` |
| `PublicCancelPageSubscriptionCancelSecretCancelGetError` | `src/AlgovoiCoUk/Errors/PublicCancelPageSubscriptionCancelSecretCancelGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

