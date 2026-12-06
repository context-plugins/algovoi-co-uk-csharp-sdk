using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// POST /ap2/intent — agent submits a signed IntentMandate.
/// </summary>
public record Ap2IntentRequest
{
    /// <summary>
    /// Represents the user's purchase intent.
    /// <para>
    /// For human-present flows this contains the core shopping bounds. For
    /// human-not-present flows additional fields will be added in future spec
    /// versions.
    /// </para>
    /// <para>
    /// Spec source: ap2/types/mandate.py
    /// </para>
    /// </summary>
    [JsonPropertyName("mandate")]
    public required IntentMandate Mandate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional base64url SD-JWT-VC authorizing the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user_authorization")]
    public UserAuthorizationAp2IntentRequest? UserAuthorization { get; init; }
}
