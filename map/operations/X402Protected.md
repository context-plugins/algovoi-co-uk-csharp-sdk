<!-- Generated file — do not edit; regenerated with the SDK. -->

# X402Protected — operations

Accessor: `client.X402Protected` · Source: `src/AlgovoiCoUk/Api/X402Protected.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetProtectedResourceProtectedResourceIdGet

- **Signature**: `GetProtectedResourceProtectedResourceIdGet(GetProtectedResourceProtectedResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<GetProtectedResourceProtectedResourceIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProtectedResourceProtectedResourceIdGetRequest` | `src/AlgovoiCoUk/Requests/X402Protected/GetProtectedResourceProtectedResourceIdGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XPaymentModel` | `src/AlgovoiCoUk/Models/AnyOf/XPaymentModel.cs` |
| `PaymentSignature` | `src/AlgovoiCoUk/Models/AnyOf/PaymentSignature.cs` |
| `XAtbCredential` | `src/AlgovoiCoUk/Models/AnyOf/XAtbCredential.cs` |
| `XAtbZkCredential` | `src/AlgovoiCoUk/Models/AnyOf/XAtbZkCredential.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `GetProtectedResourceProtectedResourceIdGetError` | `src/AlgovoiCoUk/Errors/GetProtectedResourceProtectedResourceIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

