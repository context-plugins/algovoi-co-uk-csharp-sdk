<!-- Generated file — do not edit; regenerated with the SDK. -->

# PayableIdentity — operations

Accessor: `client.PayableIdentity` · Source: `src/AlgovoiCoUk/Api/PayableIdentity.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### VerifyReceiptPostV1ReceiptVerifyPost

- **Signature**: `VerifyReceiptPostV1ReceiptVerifyPost(VerifyReceiptPostV1ReceiptVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi`
- **Error**: `ApiException<VerifyReceiptPostV1ReceiptVerifyPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyReceiptPostV1ReceiptVerifyPostRequest` | `src/AlgovoiCoUk/Requests/PayableIdentity/VerifyReceiptPostV1ReceiptVerifyPostRequest.cs` |
| `ReceiptVerifyRequest` | `src/AlgovoiCoUk/Models/ReceiptVerifyRequest.cs` |
| `ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi` | `src/AlgovoiCoUk/Models/ReceiptVerifyResponseAlgoVoiPayableCorePayableIdentityApi.cs` |
| `VerifyReceiptPostV1ReceiptVerifyPostError` | `src/AlgovoiCoUk/Errors/VerifyReceiptPostV1ReceiptVerifyPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

