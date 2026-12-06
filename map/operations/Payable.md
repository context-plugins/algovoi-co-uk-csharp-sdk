<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payable — operations

Accessor: `client.Payable` · Source: `src/AlgovoiCoUk/Api/Payable.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NegotiateCapabilitiesPayV1NegotiateGet

- **Signature**: `NegotiateCapabilitiesPayV1NegotiateGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### NegotiatePayV1NegotiatePost

- **Signature**: `NegotiatePayV1NegotiatePost(NegotiatePayV1NegotiatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<NegotiatePayV1NegotiatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NegotiatePayV1NegotiatePostRequest` | `src/AlgovoiCoUk/Requests/Payable/NegotiatePayV1NegotiatePostRequest.cs` |
| `NegotiateRequest` | `src/AlgovoiCoUk/Models/NegotiateRequest.cs` |
| `NegotiatePayV1NegotiatePostError` | `src/AlgovoiCoUk/Errors/NegotiatePayV1NegotiatePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PayComplianceReceiptPayV1ComplianceReceiptPost

- **Signature**: `PayComplianceReceiptPayV1ComplianceReceiptPost(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### PayScreenUrlPayV1ScreenUrlPost

- **Signature**: `PayScreenUrlPayV1ScreenUrlPost(PayScreenUrlPayV1ScreenUrlPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PayScreenUrlPayV1ScreenUrlPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [402] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PayScreenUrlPayV1ScreenUrlPostRequest` | `src/AlgovoiCoUk/Requests/Payable/PayScreenUrlPayV1ScreenUrlPostRequest.cs` |
| `XPaymentModel` | `src/AlgovoiCoUk/Models/AnyOf/XPaymentModel.cs` |
| `PayableUrlScreenRequest` | `src/AlgovoiCoUk/Models/PayableUrlScreenRequest.cs` |
| `PayScreenUrlPayV1ScreenUrlPostError` | `src/AlgovoiCoUk/Errors/PayScreenUrlPayV1ScreenUrlPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PayVerifyReceiptPayV1VerifyReceiptPost

- **Signature**: `PayVerifyReceiptPayV1VerifyReceiptPost(PayVerifyReceiptPayV1VerifyReceiptPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PayVerifyReceiptPayV1VerifyReceiptPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [402] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PayVerifyReceiptPayV1VerifyReceiptPostRequest` | `src/AlgovoiCoUk/Requests/Payable/PayVerifyReceiptPayV1VerifyReceiptPostRequest.cs` |
| `XPaymentModel` | `src/AlgovoiCoUk/Models/AnyOf/XPaymentModel.cs` |
| `PayableReceiptVerifyRequest` | `src/AlgovoiCoUk/Models/PayableReceiptVerifyRequest.cs` |
| `PayVerifyReceiptPayV1VerifyReceiptPostError` | `src/AlgovoiCoUk/Errors/PayVerifyReceiptPayV1VerifyReceiptPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PayVerifyRfc9421PayV1VerifyRfc9421Post

- **Signature**: `PayVerifyRfc9421PayV1VerifyRfc9421Post(PayVerifyRfc9421PayV1VerifyRfc9421PostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PayVerifyRfc9421PayV1VerifyRfc9421PostError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [402] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PayVerifyRfc9421PayV1VerifyRfc9421PostRequest` | `src/AlgovoiCoUk/Requests/Payable/PayVerifyRfc9421PayV1VerifyRfc9421PostRequest.cs` |
| `XPaymentModel` | `src/AlgovoiCoUk/Models/AnyOf/XPaymentModel.cs` |
| `PayableRfc9421VerifyRequest` | `src/AlgovoiCoUk/Models/PayableRfc9421VerifyRequest.cs` |
| `PayVerifyRfc9421PayV1VerifyRfc9421PostError` | `src/AlgovoiCoUk/Errors/PayVerifyRfc9421PayV1VerifyRfc9421PostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PayableIndexPayV1IndexGet

- **Signature**: `PayableIndexPayV1IndexGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### ProbeCompliancePayV1ComplianceReceiptGet

- **Signature**: `ProbeCompliancePayV1ComplianceReceiptGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### ProbeReceiptPayV1VerifyReceiptGet

- **Signature**: `ProbeReceiptPayV1VerifyReceiptGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### ProbeRfc9421PayV1VerifyRfc9421Get

- **Signature**: `ProbeRfc9421PayV1VerifyRfc9421Get(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### ProbeUrlScreenPayV1ScreenUrlGet

- **Signature**: `ProbeUrlScreenPayV1ScreenUrlGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

