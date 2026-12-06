<!-- Generated file — do not edit; regenerated with the SDK. -->

# Compliance — operations

Accessor: `client.Compliance` · Source: `src/AlgovoiCoUk/Api/Compliance.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttestationComplianceAttestationGet

- **Signature**: `AttestationComplianceAttestationGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

### GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGet

- **Signature**: `GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGet(GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SettledPaymentRef`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `SettlementEvidenceResponse`
- **Error**: `ApiException<GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest` | `src/AlgovoiCoUk/Requests/Compliance/GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `SettlementEvidenceResponse` | `src/AlgovoiCoUk/Models/SettlementEvidenceResponse.cs` |
| `GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError` | `src/AlgovoiCoUk/Errors/GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ScreenComplianceScreenPost

- **Signature**: `ScreenComplianceScreenPost(ScreenComplianceScreenPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ScreenResponse`
- **Error**: `ApiException<ScreenComplianceScreenPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScreenComplianceScreenPostRequest` | `src/AlgovoiCoUk/Requests/Compliance/ScreenComplianceScreenPostRequest.cs` |
| `ScreenRequest` | `src/AlgovoiCoUk/Models/ScreenRequest.cs` |
| `ScreenResponse` | `src/AlgovoiCoUk/Models/ScreenResponse.cs` |
| `ScreenComplianceScreenPostError` | `src/AlgovoiCoUk/Errors/ScreenComplianceScreenPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### TrustQueryComplianceTrustQueryPost

- **Signature**: `TrustQueryComplianceTrustQueryPost(TrustQueryComplianceTrustQueryPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `TrustQueryResponse`
- **Error**: `ApiException<TrustQueryComplianceTrustQueryPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TrustQueryComplianceTrustQueryPostRequest` | `src/AlgovoiCoUk/Requests/Compliance/TrustQueryComplianceTrustQueryPostRequest.cs` |
| `TrustQueryRequest` | `src/AlgovoiCoUk/Models/TrustQueryRequest.cs` |
| `TrustQueryResponse` | `src/AlgovoiCoUk/Models/TrustQueryResponse.cs` |
| `TrustQueryComplianceTrustQueryPostError` | `src/AlgovoiCoUk/Errors/TrustQueryComplianceTrustQueryPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### VerifyReceiptV1ReceiptVerifyPost

- **Signature**: `VerifyReceiptV1ReceiptVerifyPost(VerifyReceiptV1ReceiptVerifyPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ReceiptVerifyResponse`
- **Error**: `ApiException<VerifyReceiptV1ReceiptVerifyPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyReceiptV1ReceiptVerifyPostRequest` | `src/AlgovoiCoUk/Requests/Compliance/VerifyReceiptV1ReceiptVerifyPostRequest.cs` |
| `ReceiptVerifyRequest` | `src/AlgovoiCoUk/Models/ReceiptVerifyRequest.cs` |
| `ReceiptVerifyResponse` | `src/AlgovoiCoUk/Models/ReceiptVerifyResponse.cs` |
| `VerifyReceiptV1ReceiptVerifyPostError` | `src/AlgovoiCoUk/Errors/VerifyReceiptV1ReceiptVerifyPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

