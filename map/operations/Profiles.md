<!-- Generated file — do not edit; regenerated with the SDK. -->

# Profiles — operations

Accessor: `client.Profiles` · Source: `src/AlgovoiCoUk/Api/Profiles.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetFreebie

- **Server group**: `DefaultAlgoVoiAgentTrustBenchDiscoveryApi`
- **Signature**: `GetFreebie(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

### GetProfile

- **Server group**: `DefaultAlgoVoiAgentTrustBenchDiscoveryApi`
- **Signature**: `GetProfile(GetProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorGetProfile402([NotNullWhen(true)] out ErrorGetProfile402? value)` [402] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProfileRequest` | `src/AlgovoiCoUk/Requests/Profiles/GetProfileRequest.cs` |
| `GetProfileError` | `src/AlgovoiCoUk/Errors/GetProfileError.cs` |
| `ErrorGetProfile402` | `src/AlgovoiCoUk/Models/ErrorGetProfile402.cs` |

