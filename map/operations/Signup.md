<!-- Generated file — do not edit; regenerated with the SDK. -->

# Signup — operations

Accessor: `client.Signup` · Source: `src/AlgovoiCoUk/Api/Signup.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CloudSignupProxyCloudSignupCreatePost

- **Signature**: `CloudSignupProxyCloudSignupCreatePost(CloudSignupProxyCloudSignupCreatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CloudSignupProxyCloudSignupCreatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CloudSignupProxyCloudSignupCreatePostRequest` | `src/AlgovoiCoUk/Requests/Signup/CloudSignupProxyCloudSignupCreatePostRequest.cs` |
| `CloudSignupProxyCloudSignupCreatePostError` | `src/AlgovoiCoUk/Errors/CloudSignupProxyCloudSignupCreatePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

### SignupProxySignupCreatePost

- **Signature**: `SignupProxySignupCreatePost(SignupProxySignupCreatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `JsonElement`
- **Error**: `ApiException<SignupProxySignupCreatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SignupProxySignupCreatePostRequest` | `src/AlgovoiCoUk/Requests/Signup/SignupProxySignupCreatePostRequest.cs` |
| `SignupProxySignupCreatePostError` | `src/AlgovoiCoUk/Errors/SignupProxySignupCreatePostError.cs` |
| `HttpValidationError` | `src/AlgovoiCoUk/Models/HttpValidationError.cs` |

