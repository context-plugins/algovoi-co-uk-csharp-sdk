<!-- Generated file — do not edit; regenerated with the SDK. -->

# Checkout — operations

Accessor: `client.Checkout` · Source: `src/AlgovoiCoUk/Api/Checkout.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AbandonCheckoutCheckoutTokenAbandonPost

- **Signature**: `AbandonCheckoutCheckoutTokenAbandonPost(AbandonCheckoutCheckoutTokenAbandonPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<AbandonCheckoutCheckoutTokenAbandonPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AbandonCheckoutCheckoutTokenAbandonPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/AbandonCheckoutCheckoutTokenAbandonPostRequest.cs` |
| `AbandonCheckoutCheckoutTokenAbandonPostError` | `src/AlgovoiCoUk/Errors/AbandonCheckoutCheckoutTokenAbandonPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CancelCheckoutCheckoutTokenCancelPost

- **Signature**: `CancelCheckoutCheckoutTokenCancelPost(CancelCheckoutCheckoutTokenCancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CancelCheckoutCheckoutTokenCancelPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelCheckoutCheckoutTokenCancelPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/CancelCheckoutCheckoutTokenCancelPostRequest.cs` |
| `CancelCheckoutRequest` | `src/AlgovoiCoUk/Models/CancelCheckoutRequest.cs` |
| `CancelCheckoutCheckoutTokenCancelPostError` | `src/AlgovoiCoUk/Errors/CancelCheckoutCheckoutTokenCancelPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CheckoutBuildTxnCheckoutTokenBuildTxnGet

- **Signature**: `CheckoutBuildTxnCheckoutTokenBuildTxnGet(CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `Sender`
- **Query params (wire ← C#)**: `sender` ← `Sender`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CheckoutBuildTxnCheckoutTokenBuildTxnGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest` | `src/AlgovoiCoUk/Requests/Checkout/CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest.cs` |
| `CheckoutBuildTxnCheckoutTokenBuildTxnGetError` | `src/AlgovoiCoUk/Errors/CheckoutBuildTxnCheckoutTokenBuildTxnGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CheckoutQrCheckoutTokenQrGet

- **Signature**: `CheckoutQrCheckoutTokenQrGet(CheckoutQrCheckoutTokenQrGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `Data`
- **Query params (wire ← C#)**: `data` ← `Data`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CheckoutQrCheckoutTokenQrGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckoutQrCheckoutTokenQrGetRequest` | `src/AlgovoiCoUk/Requests/Checkout/CheckoutQrCheckoutTokenQrGetRequest.cs` |
| `CheckoutQrCheckoutTokenQrGetError` | `src/AlgovoiCoUk/Errors/CheckoutQrCheckoutTokenQrGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CheckoutStatusCheckoutTokenStatusGet

- **Signature**: `CheckoutStatusCheckoutTokenStatusGet(CheckoutStatusCheckoutTokenStatusGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CheckoutStatusCheckoutTokenStatusGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckoutStatusCheckoutTokenStatusGetRequest` | `src/AlgovoiCoUk/Requests/Checkout/CheckoutStatusCheckoutTokenStatusGetRequest.cs` |
| `CheckoutStatusCheckoutTokenStatusGetError` | `src/AlgovoiCoUk/Errors/CheckoutStatusCheckoutTokenStatusGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### CheckoutSubmitTxnCheckoutTokenSubmitTxnPost

- **Signature**: `CheckoutSubmitTxnCheckoutTokenSubmitTxnPost(CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest.cs` |
| `CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError` | `src/AlgovoiCoUk/Errors/CheckoutSubmitTxnCheckoutTokenSubmitTxnPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### DetectPaymentCheckoutTokenDetectGet

- **Signature**: `DetectPaymentCheckoutTokenDetectGet(DetectPaymentCheckoutTokenDetectGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<DetectPaymentCheckoutTokenDetectGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetectPaymentCheckoutTokenDetectGetRequest` | `src/AlgovoiCoUk/Requests/Checkout/DetectPaymentCheckoutTokenDetectGetRequest.cs` |
| `DetectPaymentCheckoutTokenDetectGetError` | `src/AlgovoiCoUk/Errors/DetectPaymentCheckoutTokenDetectGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### SubmitSponsoredCheckoutTokenSubmitSponsoredPost

- **Signature**: `SubmitSponsoredCheckoutTokenSubmitSponsoredPost(SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<SubmitSponsoredCheckoutTokenSubmitSponsoredPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest.cs` |
| `SubmitSponsoredCheckoutTokenSubmitSponsoredPostError` | `src/AlgovoiCoUk/Errors/SubmitSponsoredCheckoutTokenSubmitSponsoredPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### VerifyCheckoutCheckoutTokenVerifyPost

- **Signature**: `VerifyCheckoutCheckoutTokenVerifyPost(VerifyCheckoutCheckoutTokenVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `Body`
- **Returns**: `CheckoutVerifyResponse`
- **Error**: `ApiException<VerifyCheckoutCheckoutTokenVerifyPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyCheckoutCheckoutTokenVerifyPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/VerifyCheckoutCheckoutTokenVerifyPostRequest.cs` |
| `CheckoutVerifyRequest` | `src/AlgovoiCoUk/Models/CheckoutVerifyRequest.cs` |
| `CheckoutVerifyResponse` | `src/AlgovoiCoUk/Models/CheckoutVerifyResponse.cs` |
| `VerifyCheckoutCheckoutTokenVerifyPostError` | `src/AlgovoiCoUk/Errors/VerifyCheckoutCheckoutTokenVerifyPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainBridgeInfoCheckoutTokenXchainBridgeInfoGet

- **Signature**: `XchainBridgeInfoCheckoutTokenXchainBridgeInfoGet(XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest.cs` |
| `XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError` | `src/AlgovoiCoUk/Errors/XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainBridgeSendCheckoutTokenXchainBridgeSendPost

- **Signature**: `XchainBridgeSendCheckoutTokenXchainBridgeSendPost(XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainBridgeSendCheckoutTokenXchainBridgeSendPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest.cs` |
| `XchainBridgeSendCheckoutTokenXchainBridgeSendPostError` | `src/AlgovoiCoUk/Errors/XchainBridgeSendCheckoutTokenXchainBridgeSendPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGet

- **Signature**: `XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGet(XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`, `TxHash`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest.cs` |
| `XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError` | `src/AlgovoiCoUk/Errors/XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainOptinSubmitCheckoutTokenXchainOptinSubmitPost

- **Signature**: `XchainOptinSubmitCheckoutTokenXchainOptinSubmitPost(XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest.cs` |
| `XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError` | `src/AlgovoiCoUk/Errors/XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainPrepareCheckoutTokenXchainPreparePost

- **Signature**: `XchainPrepareCheckoutTokenXchainPreparePost(XchainPrepareCheckoutTokenXchainPreparePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainPrepareCheckoutTokenXchainPreparePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainPrepareCheckoutTokenXchainPreparePostRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainPrepareCheckoutTokenXchainPreparePostRequest.cs` |
| `XchainPrepareCheckoutTokenXchainPreparePostError` | `src/AlgovoiCoUk/Errors/XchainPrepareCheckoutTokenXchainPreparePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainPrepareOptinCheckoutTokenXchainPrepareOptinPost

- **Signature**: `XchainPrepareOptinCheckoutTokenXchainPrepareOptinPost(XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest.cs` |
| `XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError` | `src/AlgovoiCoUk/Errors/XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPost

- **Signature**: `XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPost(XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest.cs` |
| `XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError` | `src/AlgovoiCoUk/Errors/XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### XchainSubmitCheckoutTokenXchainSubmitPost

- **Signature**: `XchainSubmitCheckoutTokenXchainSubmitPost(XchainSubmitCheckoutTokenXchainSubmitPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `JsonElement`
- **Error**: `ApiException<XchainSubmitCheckoutTokenXchainSubmitPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XchainSubmitCheckoutTokenXchainSubmitPostRequest` | `src/AlgovoiCoUk/Requests/Checkout/XchainSubmitCheckoutTokenXchainSubmitPostRequest.cs` |
| `XchainSubmitCheckoutTokenXchainSubmitPostError` | `src/AlgovoiCoUk/Errors/XchainSubmitCheckoutTokenXchainSubmitPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

