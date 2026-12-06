<!-- Generated file — do not edit; regenerated with the SDK. -->

# PaymentLinks — operations

Accessor: `client.PaymentLinks` · Source: `src/AlgovoiCoUk/Api/PaymentLinks.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDynamicPaymentLinkV1PaymentLinksPost

- **Signature**: `CreateDynamicPaymentLinkV1PaymentLinksPost(CreateDynamicPaymentLinkV1PaymentLinksPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `DynamicPaymentLinkResponse`
- **Error**: `ApiException<CreateDynamicPaymentLinkV1PaymentLinksPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDynamicPaymentLinkV1PaymentLinksPostRequest` | `src/AlgovoiCoUk/Requests/PaymentLinks/CreateDynamicPaymentLinkV1PaymentLinksPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `DynamicPaymentLinkCreate` | `src/AlgovoiCoUk/Models/DynamicPaymentLinkCreate.cs` |
| `DynamicPaymentLinkResponse` | `src/AlgovoiCoUk/Models/DynamicPaymentLinkResponse.cs` |
| `CreateDynamicPaymentLinkV1PaymentLinksPostError` | `src/AlgovoiCoUk/Errors/CreateDynamicPaymentLinkV1PaymentLinksPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

