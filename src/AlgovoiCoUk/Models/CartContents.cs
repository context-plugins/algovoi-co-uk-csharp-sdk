using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Models;

/// <summary>
/// The detailed contents of a cart.
/// <para>
/// This object is signed by the merchant to create a CartMandate (the
/// signature travels in CartMandate.merchant_authorization as a base64url JWT).
/// </para>
/// <para>
/// Spec source: ap2/types/mandate.py
/// </para>
/// </summary>
public record CartContents
{
    /// <summary>
    /// A unique identifier for this cart.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, the merchant requires the user to confirm the cart before the purchase can be completed.
    /// </summary>
    [JsonPropertyName("user_cart_confirmation_required")]
    public required bool UserCartConfirmationRequired { get; init; }

    /// <summary>
    /// The W3C PaymentRequest object to initiate payment. This contains the items being purchased, prices, and the set of payment methods accepted by the merchant for this cart.
    /// </summary>
    [JsonPropertyName("payment_request")]
    public required PaymentRequestCartContents PaymentRequest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When this cart expires, in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("cart_expiry")]
    public required string CartExpiry
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the merchant.
    /// </summary>
    [JsonPropertyName("merchant_name")]
    public required string MerchantName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
