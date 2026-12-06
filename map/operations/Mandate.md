<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mandate — operations

Accessor: `client.Mandate` · Source: `src/AlgovoiCoUk/Api/Mandate.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MandatePayMandatePayPost

- **Signature**: `MandatePayMandatePayPost(MandatePayMandatePayPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `MandatePayResponse`
- **Error**: `ApiException<MandatePayMandatePayPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MandatePayMandatePayPostRequest` | `src/AlgovoiCoUk/Requests/Mandate/MandatePayMandatePayPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `MandatePayRequest` | `src/AlgovoiCoUk/Models/MandatePayRequest.cs` |
| `MandatePayResponse` | `src/AlgovoiCoUk/Models/MandatePayResponse.cs` |
| `MandatePayMandatePayPostError` | `src/AlgovoiCoUk/Errors/MandatePayMandatePayPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

