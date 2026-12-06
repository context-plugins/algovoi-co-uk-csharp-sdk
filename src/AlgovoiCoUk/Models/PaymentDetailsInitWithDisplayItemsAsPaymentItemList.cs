using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// W3C PaymentDetailsInit: the details of the payment being requested.
/// <para>
/// Spec: https://www.w3.org/TR/payment-request/#dom-paymentdetailsinit
/// </para>
/// </summary>
public record PaymentDetailsInitWithDisplayItemsAsPaymentItemList
{
    /// <summary>
    /// Unique identifier for the payment request.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Items displayed to the user.
    /// </summary>
    [JsonPropertyName("display_items")]
    public required IReadOnlyList<PaymentItemVariantOcpagy> DisplayItems
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shipping_options")]
    public ShippingOptions? ShippingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modifiers")]
    public Modifiers? Modifiers { get; init; }

    /// <summary>
    /// The total payment amount.
    /// </summary>
    [JsonPropertyName("total")]
    public required PaymentItemVariantCcydls Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentDetailsInitWithDisplayItemsAsPaymentItemList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && DisplayItems.ValueEquals(other.DisplayItems)
            && ShippingOptions.ValueEquals(other.ShippingOptions)
            && Modifiers.ValueEquals(other.Modifiers)
            && Total.ValueEquals(other.Total)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(DisplayItems);
        hash.AddValue(ShippingOptions);
        hash.AddValue(Modifiers);
        hash.AddValue(Total);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
