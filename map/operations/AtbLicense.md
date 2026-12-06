<!-- Generated file — do not edit; regenerated with the SDK. -->

# AtbLicense — operations

Accessor: `client.AtbLicense` · Source: `src/AlgovoiCoUk/Api/AtbLicense.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateAtbLicenseActivatePost

- **Signature**: `ActivateAtbLicenseActivatePost(ActivateAtbLicenseActivatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ActivateResponse`
- **Error**: `ApiException<ActivateAtbLicenseActivatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateAtbLicenseActivatePostRequest` | `src/AlgovoiCoUk/Requests/AtbLicense/ActivateAtbLicenseActivatePostRequest.cs` |
| `ActivateRequest` | `src/AlgovoiCoUk/Models/ActivateRequest.cs` |
| `ActivateResponse` | `src/AlgovoiCoUk/Models/ActivateResponse.cs` |
| `ActivateAtbLicenseActivatePostError` | `src/AlgovoiCoUk/Errors/ActivateAtbLicenseActivatePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

