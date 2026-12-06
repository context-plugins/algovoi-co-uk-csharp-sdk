<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecurrPublic — operations

Accessor: `client.RecurrPublic` · Source: `src/AlgovoiCoUk/Api/RecurrPublic.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PortalPageRecurrPortalGet

- **Signature**: `PortalPageRecurrPortalGet(PortalPageRecurrPortalGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `chain` ← `Chain`
- **Returns**: `string`
- **Error**: `ApiException<PortalPageRecurrPortalGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PortalPageRecurrPortalGetRequest` | `src/AlgovoiCoUk/Requests/RecurrPublic/PortalPageRecurrPortalGetRequest.cs` |
| `PortalPageRecurrPortalGetError` | `src/AlgovoiCoUk/Errors/PortalPageRecurrPortalGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PublicCancelCommitRecurrCancelCancelSecretPost

- **Signature**: `PublicCancelCommitRecurrCancelCancelSecretPost(PublicCancelCommitRecurrCancelCancelSecretPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CancelSecret`
- **Returns**: `string`
- **Error**: `ApiException<PublicCancelCommitRecurrCancelCancelSecretPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublicCancelCommitRecurrCancelCancelSecretPostRequest` | `src/AlgovoiCoUk/Requests/RecurrPublic/PublicCancelCommitRecurrCancelCancelSecretPostRequest.cs` |
| `PublicCancelCommitRecurrCancelCancelSecretPostError` | `src/AlgovoiCoUk/Errors/PublicCancelCommitRecurrCancelCancelSecretPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PublicCancelPageRecurrCancelCancelSecretGet

- **Signature**: `PublicCancelPageRecurrCancelCancelSecretGet(PublicCancelPageRecurrCancelCancelSecretGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CancelSecret`
- **Returns**: `string`
- **Error**: `ApiException<PublicCancelPageRecurrCancelCancelSecretGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublicCancelPageRecurrCancelCancelSecretGetRequest` | `src/AlgovoiCoUk/Requests/RecurrPublic/PublicCancelPageRecurrCancelCancelSecretGetRequest.cs` |
| `PublicCancelPageRecurrCancelCancelSecretGetError` | `src/AlgovoiCoUk/Errors/PublicCancelPageRecurrCancelCancelSecretGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

