<!-- Generated file — do not edit; regenerated with the SDK. -->

# SuiteStore — operations

Accessor: `client.SuiteStore` · Source: `src/AlgovoiCoUk/Api/SuiteStore.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SuiteStoreActivateSuiteStoreOrderTokenActivatePost

- **Signature**: `SuiteStoreActivateSuiteStoreOrderTokenActivatePost(SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<SuiteStoreActivateSuiteStoreOrderTokenActivatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest` | `src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest.cs` |
| `ActivateBody` | `src/AlgovoiCoUk/Models/ActivateBody.cs` |
| `SuiteStoreActivateSuiteStoreOrderTokenActivatePostError` | `src/AlgovoiCoUk/Errors/SuiteStoreActivateSuiteStoreOrderTokenActivatePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### SuiteStoreCheckoutSuiteStoreCheckoutPost

- **Signature**: `SuiteStoreCheckoutSuiteStoreCheckoutPost(SuiteStoreCheckoutSuiteStoreCheckoutPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<SuiteStoreCheckoutSuiteStoreCheckoutPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuiteStoreCheckoutSuiteStoreCheckoutPostRequest` | `src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreCheckoutSuiteStoreCheckoutPostRequest.cs` |
| `CheckoutBody` | `src/AlgovoiCoUk/Models/CheckoutBody.cs` |
| `SuiteStoreCheckoutSuiteStoreCheckoutPostError` | `src/AlgovoiCoUk/Errors/SuiteStoreCheckoutSuiteStoreCheckoutPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGet

- **Signature**: `SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGet(SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest` | `src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest.cs` |
| `SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError` | `src/AlgovoiCoUk/Errors/SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### SuiteStoreSettledSuiteStoreSettledPost

- **Signature**: `SuiteStoreSettledSuiteStoreSettledPost(SuiteStoreSettledSuiteStoreSettledPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<SuiteStoreSettledSuiteStoreSettledPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuiteStoreSettledSuiteStoreSettledPostRequest` | `src/AlgovoiCoUk/Requests/SuiteStore/SuiteStoreSettledSuiteStoreSettledPostRequest.cs` |
| `SuiteStoreSettledSuiteStoreSettledPostError` | `src/AlgovoiCoUk/Errors/SuiteStoreSettledSuiteStoreSettledPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

