<!-- Generated file — do not edit; regenerated with the SDK. -->

# Customers — operations

Accessor: `client.Customers` · Source: `src/AlgovoiCoUk/Api/Customers.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomerEndpointV1CustomersPost

- **Signature**: `CreateCustomerEndpointV1CustomersPost(CreateCustomerEndpointV1CustomersPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `CustomerResponse`
- **Error**: `ApiException<CreateCustomerEndpointV1CustomersPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomerEndpointV1CustomersPostRequest` | `src/AlgovoiCoUk/Requests/Customers/CreateCustomerEndpointV1CustomersPostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `CustomerCreate` | `src/AlgovoiCoUk/Models/CustomerCreate.cs` |
| `CustomerResponse` | `src/AlgovoiCoUk/Models/CustomerResponse.cs` |
| `CreateCustomerEndpointV1CustomersPostError` | `src/AlgovoiCoUk/Errors/CreateCustomerEndpointV1CustomersPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### ListCustomersEndpointV1CustomersGet

- **Signature**: `ListCustomersEndpointV1CustomersGet(ListCustomersEndpointV1CustomersGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `tenant_id` ← `TenantId`
- **Returns**: `IReadOnlyList<CustomerResponse>`
- **Error**: `ApiException<ListCustomersEndpointV1CustomersGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomersEndpointV1CustomersGetRequest` | `src/AlgovoiCoUk/Requests/Customers/ListCustomersEndpointV1CustomersGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `XTenantId` | `src/AlgovoiCoUk/Models/AnyOf/XTenantId.cs` |
| `Authorization` | `src/AlgovoiCoUk/Models/AnyOf/Authorization.cs` |
| `CustomerResponse` | `src/AlgovoiCoUk/Models/CustomerResponse.cs` |
| `ListCustomersEndpointV1CustomersGetError` | `src/AlgovoiCoUk/Errors/ListCustomersEndpointV1CustomersGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

