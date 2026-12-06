<!-- Generated file — do not edit; regenerated with the SDK. -->

# MandatePortal — operations

Accessor: `client.MandatePortal` · Source: `src/AlgovoiCoUk/Api/MandatePortal.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetMandatePortalMandatePortalMandateIdGet

- **Signature**: `GetMandatePortalMandatePortalMandateIdGet(GetMandatePortalMandatePortalMandateIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MandateId`
- **Query params (wire ← C#)**: `include_token` ← `IncludeToken`, `tenant_id` ← `TenantId`
- **Returns**: `MandatePortalResponse`
- **Error**: `ApiException<GetMandatePortalMandatePortalMandateIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMandatePortalMandatePortalMandateIdGetRequest` | `src/AlgovoiCoUk/Requests/MandatePortal/GetMandatePortalMandatePortalMandateIdGetRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `MandatePortalResponse` | `src/AlgovoiCoUk/Models/MandatePortalResponse.cs` |
| `GetMandatePortalMandatePortalMandateIdGetError` | `src/AlgovoiCoUk/Errors/GetMandatePortalMandatePortalMandateIdGetError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PortalTopupCaptureMandatePortalMandateIdTopupCapturePost

- **Signature**: `PortalTopupCaptureMandatePortalMandateIdTopupCapturePost(PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MandateId`, `Token`
- **Query params (wire ← C#)**: `token` ← `Token`, `tenant_id` ← `TenantId`
- **Returns**: `TopupCaptureResponse`
- **Error**: `ApiException<PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest` | `src/AlgovoiCoUk/Requests/MandatePortal/PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `TopupCaptureResponse` | `src/AlgovoiCoUk/Models/TopupCaptureResponse.cs` |
| `PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError` | `src/AlgovoiCoUk/Errors/PortalTopupCaptureMandatePortalMandateIdTopupCapturePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### PortalTopupInitiateMandatePortalMandateIdTopupInitiatePost

- **Signature**: `PortalTopupInitiateMandatePortalMandateIdTopupInitiatePost(PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MandateId`, `Body`
- **Query params (wire ← C#)**: `tenant_id` ← `TenantId`
- **Returns**: `TopupInitiateResponse`
- **Error**: `ApiException<PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest` | `src/AlgovoiCoUk/Requests/MandatePortal/PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest.cs` |
| `TenantId` | `src/AlgovoiCoUk/Models/AnyOf/TenantId.cs` |
| `TopupInitiateRequest` | `src/AlgovoiCoUk/Models/TopupInitiateRequest.cs` |
| `TopupInitiateResponse` | `src/AlgovoiCoUk/Models/TopupInitiateResponse.cs` |
| `PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError` | `src/AlgovoiCoUk/Errors/PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

