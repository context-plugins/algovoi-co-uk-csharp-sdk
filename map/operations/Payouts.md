<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payouts — operations

Accessor: `client.Payouts` · Source: `src/AlgovoiCoUk/Api/Payouts.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePayoutV1PayoutsPost

- **Signature**: `CreatePayoutV1PayoutsPost(CreatePayoutV1PayoutsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `PayoutCreateResponse`
- **Error**: `ApiException<CreatePayoutV1PayoutsPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePayoutV1PayoutsPostRequest` | `src/AlgovoiCoUk/Requests/Payouts/CreatePayoutV1PayoutsPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `PayoutCreate` | `src/AlgovoiCoUk/Models/PayoutCreate.cs` |
| `PayoutCreateResponse` | `src/AlgovoiCoUk/Models/PayoutCreateResponse.cs` |
| `CreatePayoutV1PayoutsPostError` | `src/AlgovoiCoUk/Errors/CreatePayoutV1PayoutsPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

