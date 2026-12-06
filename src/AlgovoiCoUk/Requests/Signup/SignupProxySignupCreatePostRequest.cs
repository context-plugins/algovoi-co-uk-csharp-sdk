using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Signup;

/// <summary>
/// The inputs of the SignupProxySignupCreatePost operation.
/// </summary>
public sealed record SignupProxySignupCreatePostRequest
{
    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
