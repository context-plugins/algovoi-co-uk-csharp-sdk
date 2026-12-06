<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recurr — operations

Accessor: `client.Recurr` · Source: `src/AlgovoiCoUk/Api/Recurr.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ChallengeEndpointV1RecurrAuthChallengePost

- **Signature**: `ChallengeEndpointV1RecurrAuthChallengePost(ChallengeEndpointV1RecurrAuthChallengePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ChallengeResponse`
- **Error**: `ApiException<ChallengeEndpointV1RecurrAuthChallengePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ChallengeEndpointV1RecurrAuthChallengePostRequest` | `src/AlgovoiCoUk/Requests/Recurr/ChallengeEndpointV1RecurrAuthChallengePostRequest.cs` |
| `ChallengeRequest` | `src/AlgovoiCoUk/Models/ChallengeRequest.cs` |
| `ChallengeResponse` | `src/AlgovoiCoUk/Models/ChallengeResponse.cs` |
| `ChallengeEndpointV1RecurrAuthChallengePostError` | `src/AlgovoiCoUk/Errors/ChallengeEndpointV1RecurrAuthChallengePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MyInvoicesV1RecurrMeInvoicesGet

- **Signature**: `MyInvoicesV1RecurrMeInvoicesGet(MyInvoicesV1RecurrMeInvoicesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `subscription_id` ← `SubscriptionId`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<SubscriptionInvoiceResponse>`
- **Error**: `ApiException<MyInvoicesV1RecurrMeInvoicesGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MyInvoicesV1RecurrMeInvoicesGetRequest` | `src/AlgovoiCoUk/Requests/Recurr/MyInvoicesV1RecurrMeInvoicesGetRequest.cs` |
| `SubscriptionId` | `src/AlgovoiCoUk/Models/AnyOf/SubscriptionId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionInvoiceResponse` | `src/AlgovoiCoUk/Models/SubscriptionInvoiceResponse.cs` |
| `MyInvoicesV1RecurrMeInvoicesGetError` | `src/AlgovoiCoUk/Errors/MyInvoicesV1RecurrMeInvoicesGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPost

- **Signature**: `MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPost(MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest` | `src/AlgovoiCoUk/Requests/Recurr/MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError` | `src/AlgovoiCoUk/Errors/MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGet

- **Signature**: `MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGet(MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `SubscriptionResponse`
- **Error**: `ApiException<MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest` | `src/AlgovoiCoUk/Requests/Recurr/MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError` | `src/AlgovoiCoUk/Errors/MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### MySubscriptionsV1RecurrMeSubscriptionsGet

- **Signature**: `MySubscriptionsV1RecurrMeSubscriptionsGet(MySubscriptionsV1RecurrMeSubscriptionsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<SubscriptionResponse>`
- **Error**: `ApiException<MySubscriptionsV1RecurrMeSubscriptionsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MySubscriptionsV1RecurrMeSubscriptionsGetRequest` | `src/AlgovoiCoUk/Requests/Recurr/MySubscriptionsV1RecurrMeSubscriptionsGetRequest.cs` |
| `StatusMySubscriptionsV1RecurrMeSubscriptionsGet` | `src/AlgovoiCoUk/Models/AnyOf/StatusMySubscriptionsV1RecurrMeSubscriptionsGet.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SubscriptionResponse` | `src/AlgovoiCoUk/Models/SubscriptionResponse.cs` |
| `MySubscriptionsV1RecurrMeSubscriptionsGetError` | `src/AlgovoiCoUk/Errors/MySubscriptionsV1RecurrMeSubscriptionsGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### VerifyEndpointV1RecurrAuthVerifyPost

- **Signature**: `VerifyEndpointV1RecurrAuthVerifyPost(VerifyEndpointV1RecurrAuthVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `VerifyResponse`
- **Error**: `ApiException<VerifyEndpointV1RecurrAuthVerifyPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyEndpointV1RecurrAuthVerifyPostRequest` | `src/AlgovoiCoUk/Requests/Recurr/VerifyEndpointV1RecurrAuthVerifyPostRequest.cs` |
| `VerifyRequest` | `src/AlgovoiCoUk/Models/VerifyRequest.cs` |
| `VerifyResponse` | `src/AlgovoiCoUk/Models/VerifyResponse.cs` |
| `VerifyEndpointV1RecurrAuthVerifyPostError` | `src/AlgovoiCoUk/Errors/VerifyEndpointV1RecurrAuthVerifyPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

