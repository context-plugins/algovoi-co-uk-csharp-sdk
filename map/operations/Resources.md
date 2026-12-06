<!-- Generated file — do not edit; regenerated with the SDK. -->

# Resources — operations

Accessor: `client.Resources` · Source: `src/AlgovoiCoUk/Api/Resources.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetResourceResourcesResourceIdGet

- **Signature**: `GetResourceResourcesResourceIdGet(GetResourceResourcesResourceIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `ResourceResponse`
- **Error**: `ApiException<GetResourceResourcesResourceIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceResourcesResourceIdGetRequest` | `src/AlgovoiCoUk/Requests/Resources/GetResourceResourcesResourceIdGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `ResourceResponse` | `src/AlgovoiCoUk/Models/ResourceResponse.cs` |
| `GetResourceResourcesResourceIdGetError` | `src/AlgovoiCoUk/Errors/GetResourceResourcesResourceIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

