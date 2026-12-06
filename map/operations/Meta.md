<!-- Generated file — do not edit; regenerated with the SDK. -->

# Meta — operations

Accessor: `client.Meta` · Source: `src/AlgovoiCoUk/Api/Meta.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStats

- **Server group**: `DefaultAlgoVoiAgentTrustBenchDiscoveryApi`
- **Signature**: `GetStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

### Health

- **Server group**: `DefaultAlgoVoiAgentTrustBenchDiscoveryApi`
- **Signature**: `Health(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `HealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `HealthResponse` | `src/AlgovoiCoUk/Models/HealthResponse.cs` |

### OpenapiSchema

- **Server group**: `DefaultAlgoVoiAgentTrustBenchDiscoveryApi`
- **Signature**: `OpenapiSchema(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

