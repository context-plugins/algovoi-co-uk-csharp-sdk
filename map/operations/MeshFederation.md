<!-- Generated file — do not edit; regenerated with the SDK. -->

# MeshFederation — operations

Accessor: `client.MeshFederation` · Source: `src/AlgovoiCoUk/Api/MeshFederation.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### InfoSuiteStoreMeshFedInfoGet

- **Signature**: `InfoSuiteStoreMeshFedInfoGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

### ProvisionSuiteStoreMeshFedProvisionPost

- **Signature**: `ProvisionSuiteStoreMeshFedProvisionPost(ProvisionSuiteStoreMeshFedProvisionPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ProvisionSuiteStoreMeshFedProvisionPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProvisionSuiteStoreMeshFedProvisionPostRequest` | `src/AlgovoiCoUk/Requests/MeshFederation/ProvisionSuiteStoreMeshFedProvisionPostRequest.cs` |
| `ProvisionRequest` | `src/AlgovoiCoUk/Models/ProvisionRequest.cs` |
| `ProvisionSuiteStoreMeshFedProvisionPostError` | `src/AlgovoiCoUk/Errors/ProvisionSuiteStoreMeshFedProvisionPostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

