<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ap2 — operations

Accessor: `client.Ap2` · Source: `src/AlgovoiCoUk/Api/Ap2.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Ap2VerifyV1Ap2VerifyPost

- **Signature**: `Ap2VerifyV1Ap2VerifyPost(Ap2VerifyV1Ap2VerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `Ap2VerifyResponse`
- **Error**: `ApiException<Ap2VerifyV1Ap2VerifyPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Ap2VerifyV1Ap2VerifyPostRequest` | `src/AlgovoiCoUk/Requests/Ap2/Ap2VerifyV1Ap2VerifyPostRequest.cs` |
| `TenantIdAp2VerifyV1Ap2VerifyPost` | `src/AlgovoiCoUk/Models/AnyOf/TenantIdAp2VerifyV1Ap2VerifyPost.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `Ap2VerifyRequest` | `src/AlgovoiCoUk/Models/Ap2VerifyRequest.cs` |
| `Ap2VerifyResponse` | `src/AlgovoiCoUk/Models/Ap2VerifyResponse.cs` |
| `Ap2VerifyV1Ap2VerifyPostError` | `src/AlgovoiCoUk/Errors/Ap2VerifyV1Ap2VerifyPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ConfirmPaymentAp2ConfirmPost

- **Signature**: `ConfirmPaymentAp2ConfirmPost(ConfirmPaymentAp2ConfirmPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `Ap2ConfirmResponse`
- **Error**: `ApiException<ConfirmPaymentAp2ConfirmPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmPaymentAp2ConfirmPostRequest` | `src/AlgovoiCoUk/Requests/Ap2/ConfirmPaymentAp2ConfirmPostRequest.cs` |
| `TenantIdAp2VerifyV1Ap2VerifyPost` | `src/AlgovoiCoUk/Models/AnyOf/TenantIdAp2VerifyV1Ap2VerifyPost.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `Ap2ConfirmRequest` | `src/AlgovoiCoUk/Models/Ap2ConfirmRequest.cs` |
| `Ap2ConfirmResponse` | `src/AlgovoiCoUk/Models/Ap2ConfirmResponse.cs` |
| `ConfirmPaymentAp2ConfirmPostError` | `src/AlgovoiCoUk/Errors/ConfirmPaymentAp2ConfirmPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### GetStatusAp2StatusCartIdGet

- **Signature**: `GetStatusAp2StatusCartIdGet(GetStatusAp2StatusCartIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CartId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `Ap2StatusResponse`
- **Error**: `ApiException<GetStatusAp2StatusCartIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStatusAp2StatusCartIdGetRequest` | `src/AlgovoiCoUk/Requests/Ap2/GetStatusAp2StatusCartIdGetRequest.cs` |
| `TenantIdAp2VerifyV1Ap2VerifyPost` | `src/AlgovoiCoUk/Models/AnyOf/TenantIdAp2VerifyV1Ap2VerifyPost.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `Ap2StatusResponse` | `src/AlgovoiCoUk/Models/Ap2StatusResponse.cs` |
| `GetStatusAp2StatusCartIdGetError` | `src/AlgovoiCoUk/Errors/GetStatusAp2StatusCartIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### InitiatePaymentAp2PayPost

- **Signature**: `InitiatePaymentAp2PayPost(InitiatePaymentAp2PayPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `Ap2PayResponse`
- **Error**: `ApiException<InitiatePaymentAp2PayPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitiatePaymentAp2PayPostRequest` | `src/AlgovoiCoUk/Requests/Ap2/InitiatePaymentAp2PayPostRequest.cs` |
| `TenantIdAp2VerifyV1Ap2VerifyPost` | `src/AlgovoiCoUk/Models/AnyOf/TenantIdAp2VerifyV1Ap2VerifyPost.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `Ap2PayRequest` | `src/AlgovoiCoUk/Models/Ap2PayRequest.cs` |
| `Ap2PayResponse` | `src/AlgovoiCoUk/Models/Ap2PayResponse.cs` |
| `InitiatePaymentAp2PayPostError` | `src/AlgovoiCoUk/Errors/InitiatePaymentAp2PayPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ListExtensionsAp2ExtensionsGet

- **Signature**: `ListExtensionsAp2ExtensionsGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Ap2ExtensionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Ap2ExtensionsResponse` | `src/AlgovoiCoUk/Models/Ap2ExtensionsResponse.cs` |

### SubmitCartAp2CartPost

- **Signature**: `SubmitCartAp2CartPost(SubmitCartAp2CartPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `Ap2CartResponse`
- **Error**: `ApiException<SubmitCartAp2CartPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitCartAp2CartPostRequest` | `src/AlgovoiCoUk/Requests/Ap2/SubmitCartAp2CartPostRequest.cs` |
| `TenantIdAp2VerifyV1Ap2VerifyPost` | `src/AlgovoiCoUk/Models/AnyOf/TenantIdAp2VerifyV1Ap2VerifyPost.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `Ap2CartRequest` | `src/AlgovoiCoUk/Models/Ap2CartRequest.cs` |
| `Ap2CartResponse` | `src/AlgovoiCoUk/Models/Ap2CartResponse.cs` |
| `SubmitCartAp2CartPostError` | `src/AlgovoiCoUk/Errors/SubmitCartAp2CartPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### SubmitIntentAp2IntentPost

- **Signature**: `SubmitIntentAp2IntentPost(SubmitIntentAp2IntentPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `Ap2IntentResponse`
- **Error**: `ApiException<SubmitIntentAp2IntentPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitIntentAp2IntentPostRequest` | `src/AlgovoiCoUk/Requests/Ap2/SubmitIntentAp2IntentPostRequest.cs` |
| `TenantIdAp2VerifyV1Ap2VerifyPost` | `src/AlgovoiCoUk/Models/AnyOf/TenantIdAp2VerifyV1Ap2VerifyPost.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `Ap2IntentRequest` | `src/AlgovoiCoUk/Models/Ap2IntentRequest.cs` |
| `Ap2IntentResponse` | `src/AlgovoiCoUk/Models/Ap2IntentResponse.cs` |
| `SubmitIntentAp2IntentPostError` | `src/AlgovoiCoUk/Errors/SubmitIntentAp2IntentPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

