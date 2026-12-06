<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mpp — operations

Accessor: `client.Mpp` · Source: `src/AlgovoiCoUk/Api/Mpp.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteMppProbe

- **Signature**: `DeleteMppProbe(DeleteMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<DeleteMppProbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMppProbeRequest` | `src/AlgovoiCoUk/Requests/Mpp/DeleteMppProbeRequest.cs` |
| `DeleteMppProbeError` | `src/AlgovoiCoUk/Errors/DeleteMppProbeError.cs` |

### GetMppSubByResourceId

- **Signature**: `GetMppSubByResourceId(GetMppSubByResourceIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<GetMppSubByResourceIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMppSubByResourceIdRequest` | `src/AlgovoiCoUk/Requests/Mpp/GetMppSubByResourceIdRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `IdempotencyKey` | `src/AlgovoiCoUk/Models/AnyOf/IdempotencyKey.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `GetMppSubByResourceIdError` | `src/AlgovoiCoUk/Errors/GetMppSubByResourceIdError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### HeadMppProbe

- **Signature**: `HeadMppProbe(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<HeadMppProbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HeadMppProbeError` | `src/AlgovoiCoUk/Errors/HeadMppProbeError.cs` |

### MppChallengeMppChallengePost

- **Signature**: `MppChallengeMppChallengePost(MppChallengeMppChallengePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `MppChallengeResponse`
- **Error**: `ApiException<MppChallengeMppChallengePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MppChallengeMppChallengePostRequest` | `src/AlgovoiCoUk/Requests/Mpp/MppChallengeMppChallengePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `MppChallengeRequest` | `src/AlgovoiCoUk/Models/MppChallengeRequest.cs` |
| `MppChallengeResponse` | `src/AlgovoiCoUk/Models/MppChallengeResponse.cs` |
| `MppChallengeMppChallengePostError` | `src/AlgovoiCoUk/Errors/MppChallengeMppChallengePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MppProbeMppProbeDelete

- **Signature**: `MppProbeMppProbeDelete(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<MppProbeMppProbeDeleteError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MppProbeMppProbeDeleteError` | `src/AlgovoiCoUk/Errors/MppProbeMppProbeDeleteError.cs` |

### MppResourceMppResourceIdGet

- **Signature**: `MppResourceMppResourceIdGet(MppResourceMppResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<MppResourceMppResourceIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MppResourceMppResourceIdGetRequest` | `src/AlgovoiCoUk/Requests/Mpp/MppResourceMppResourceIdGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `MppResourceMppResourceIdGetError` | `src/AlgovoiCoUk/Errors/MppResourceMppResourceIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MppSubscriptionResourceMppSubResourceIdPost

- **Signature**: `MppSubscriptionResourceMppSubResourceIdPost(MppSubscriptionResourceMppSubResourceIdPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<MppSubscriptionResourceMppSubResourceIdPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MppSubscriptionResourceMppSubResourceIdPostRequest` | `src/AlgovoiCoUk/Requests/Mpp/MppSubscriptionResourceMppSubResourceIdPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `IdempotencyKey` | `src/AlgovoiCoUk/Models/AnyOf/IdempotencyKey.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `MppSubscriptionResourceMppSubResourceIdPostError` | `src/AlgovoiCoUk/Errors/MppSubscriptionResourceMppSubResourceIdPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MppVerifyReceiptMppVerifyReceiptPost

- **Signature**: `MppVerifyReceiptMppVerifyReceiptPost(MppVerifyReceiptMppVerifyReceiptPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<MppVerifyReceiptMppVerifyReceiptPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MppVerifyReceiptMppVerifyReceiptPostRequest` | `src/AlgovoiCoUk/Requests/Mpp/MppVerifyReceiptMppVerifyReceiptPostRequest.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `PayableReceiptVerifyRequest` | `src/AlgovoiCoUk/Models/PayableReceiptVerifyRequest.cs` |
| `MppVerifyReceiptMppVerifyReceiptPostError` | `src/AlgovoiCoUk/Errors/MppVerifyReceiptMppVerifyReceiptPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MppVerifyRfc9421MppVerifyRfc9421Post

- **Signature**: `MppVerifyRfc9421MppVerifyRfc9421Post(MppVerifyRfc9421MppVerifyRfc9421PostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<MppVerifyRfc9421MppVerifyRfc9421PostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MppVerifyRfc9421MppVerifyRfc9421PostRequest` | `src/AlgovoiCoUk/Requests/Mpp/MppVerifyRfc9421MppVerifyRfc9421PostRequest.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `PayableRfc9421VerifyRequest` | `src/AlgovoiCoUk/Models/PayableRfc9421VerifyRequest.cs` |
| `MppVerifyRfc9421MppVerifyRfc9421PostError` | `src/AlgovoiCoUk/Errors/MppVerifyRfc9421MppVerifyRfc9421PostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### OptionsMppProbe

- **Signature**: `OptionsMppProbe(OptionsMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<OptionsMppProbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OptionsMppProbeRequest` | `src/AlgovoiCoUk/Requests/Mpp/OptionsMppProbeRequest.cs` |
| `OptionsMppProbeError` | `src/AlgovoiCoUk/Errors/OptionsMppProbeError.cs` |

### PatchMppProbe

- **Signature**: `PatchMppProbe(PatchMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PatchMppProbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchMppProbeRequest` | `src/AlgovoiCoUk/Requests/Mpp/PatchMppProbeRequest.cs` |
| `PatchMppProbeError` | `src/AlgovoiCoUk/Errors/PatchMppProbeError.cs` |

### PostMppProbe

- **Signature**: `PostMppProbe(PostMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PostMppProbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostMppProbeRequest` | `src/AlgovoiCoUk/Requests/Mpp/PostMppProbeRequest.cs` |
| `PostMppProbeError` | `src/AlgovoiCoUk/Errors/PostMppProbeError.cs` |

### PutMppProbe

- **Signature**: `PutMppProbe(PutMppProbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PutMppProbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMppProbeRequest` | `src/AlgovoiCoUk/Requests/Mpp/PutMppProbeRequest.cs` |
| `PutMppProbeError` | `src/AlgovoiCoUk/Errors/PutMppProbeError.cs` |

