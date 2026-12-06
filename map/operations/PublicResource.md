<!-- Generated file — do not edit; regenerated with the SDK. -->

# PublicResource — operations

Accessor: `client.PublicResource` · Source: `src/AlgovoiCoUk/Api/PublicResource.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PublicResourceRTenantShortIdResourceIdGet

- **Signature**: `PublicResourceRTenantShortIdResourceIdGet(PublicResourceRTenantShortIdResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TenantShortId`, `ResourceId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<PublicResourceRTenantShortIdResourceIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [402, 404] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublicResourceRTenantShortIdResourceIdGetRequest` | `src/AlgovoiCoUk/Requests/PublicResource/PublicResourceRTenantShortIdResourceIdGetRequest.cs` |
| `XPaymentModel` | `src/AlgovoiCoUk/Models/AnyOf/XPaymentModel.cs` |
| `PaymentSignature` | `src/AlgovoiCoUk/Models/AnyOf/PaymentSignature.cs` |
| `XAtbCredential` | `src/AlgovoiCoUk/Models/AnyOf/XAtbCredential.cs` |
| `XAtbZkCredential` | `src/AlgovoiCoUk/Models/AnyOf/XAtbZkCredential.cs` |
| `PublicResourceRTenantShortIdResourceIdGetError` | `src/AlgovoiCoUk/Errors/PublicResourceRTenantShortIdResourceIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

