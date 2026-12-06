using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Subset of merchant info safe to expose on a public endpoint.
/// </summary>
public record HostedAuthMerchant
{
    /// <summary>
    /// Merchant display name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Merchant logo, if uploaded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_url")]
    public LogoUrl? LogoUrl { get; init; }

    /// <summary>
    /// Hex colour, e.g. #3b82f6
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand_primary_color")]
    public BrandPrimaryColor? BrandPrimaryColor { get; init; }

    /// <summary>
    /// Customer support contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_email")]
    public ContactEmail? ContactEmail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
