<!-- Generated file — do not edit; regenerated with the SDK. -->

# Discovery — operations

Accessor: `client.Discovery` · Source: `src/AlgovoiCoUk/Api/Discovery.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListResources

- **Server group**: `DefaultAlgoVoiAgentTrustBenchDiscoveryApi`
- **Signature**: `ListResources(ListResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `origin` ← `Origin`
- **Returns**: `DiscoveryResourcesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListResourcesRequest` | `src/AlgovoiCoUk/Requests/Discovery/ListResourcesRequest.cs` |
| `DiscoveryResourcesResponse` | `src/AlgovoiCoUk/Models/DiscoveryResourcesResponse.cs` |

### WellKnownX402

- **Server group**: `DefaultAlgoVoiAgentTrustBenchDiscoveryApi`
- **Signature**: `WellKnownX402(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

