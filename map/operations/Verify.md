<!-- Generated file — do not edit; regenerated with the SDK. -->

# Verify — operations

Accessor: `client.Verify` · Source: `src/AlgovoiCoUk/Api/Verify.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActionRefInfoVerifyActionRefGet

- **Signature**: `ActionRefInfoVerifyActionRefGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### ExplainVerifyRfc9421ExplainPost

- **Signature**: `ExplainVerifyRfc9421ExplainPost(ExplainVerifyRfc9421ExplainPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ExplainVerifyRfc9421ExplainPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExplainVerifyRfc9421ExplainPostRequest` | `src/AlgovoiCoUk/Requests/Verify/ExplainVerifyRfc9421ExplainPostRequest.cs` |
| `ExplainVerifyRfc9421ExplainPostError` | `src/AlgovoiCoUk/Errors/ExplainVerifyRfc9421ExplainPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MppVerifyV1VerifyPost

- **Signature**: `MppVerifyV1VerifyPost(MppVerifyV1VerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `MppVerifyResponse`
- **Error**: `ApiException<MppVerifyV1VerifyPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MppVerifyV1VerifyPostRequest` | `src/AlgovoiCoUk/Requests/Verify/MppVerifyV1VerifyPostRequest.cs` |
| `TenantIdMppVerifyV1VerifyPost` | `src/AlgovoiCoUk/Models/AnyOf/TenantIdMppVerifyV1VerifyPost.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `MppVerifyRequest` | `src/AlgovoiCoUk/Models/MppVerifyRequest.cs` |
| `MppVerifyResponse` | `src/AlgovoiCoUk/Models/MppVerifyResponse.cs` |
| `MppVerifyV1VerifyPostError` | `src/AlgovoiCoUk/Errors/MppVerifyV1VerifyPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### Rfc9421InfoVerifyRfc9421Get

- **Signature**: `Rfc9421InfoVerifyRfc9421Get(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### SignDemoVerifyRfc9421SignPost

- **Signature**: `SignDemoVerifyRfc9421SignPost(SignDemoVerifyRfc9421SignPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<SignDemoVerifyRfc9421SignPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SignDemoVerifyRfc9421SignPostRequest` | `src/AlgovoiCoUk/Requests/Verify/SignDemoVerifyRfc9421SignPostRequest.cs` |
| `SignDemoVerifyRfc9421SignPostError` | `src/AlgovoiCoUk/Errors/SignDemoVerifyRfc9421SignPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### VerifyActionRefVerifyActionRefPost

- **Signature**: `VerifyActionRefVerifyActionRefPost(VerifyActionRefVerifyActionRefPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ActionRefResponse`
- **Error**: `ApiException<VerifyActionRefVerifyActionRefPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyActionRefVerifyActionRefPostRequest` | `src/AlgovoiCoUk/Requests/Verify/VerifyActionRefVerifyActionRefPostRequest.cs` |
| `ActionRefRequest` | `src/AlgovoiCoUk/Models/ActionRefRequest.cs` |
| `ActionRefResponse` | `src/AlgovoiCoUk/Models/ActionRefResponse.cs` |
| `VerifyActionRefVerifyActionRefPostError` | `src/AlgovoiCoUk/Errors/VerifyActionRefVerifyActionRefPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### VerifyVerifyPost

- **Signature**: `VerifyVerifyPost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### VerifyVerifyRfc9421Post

- **Signature**: `VerifyVerifyRfc9421Post(VerifyVerifyRfc9421PostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<VerifyVerifyRfc9421PostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyVerifyRfc9421PostRequest` | `src/AlgovoiCoUk/Requests/Verify/VerifyVerifyRfc9421PostRequest.cs` |
| `VerifyVerifyRfc9421PostError` | `src/AlgovoiCoUk/Errors/VerifyVerifyRfc9421PostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

