using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Extensions;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Models;

/// <summary>
/// The W3C PaymentRequest object to initiate payment. This contains the items being purchased, prices, and the set of payment methods accepted by the merchant for this cart.
/// </summary>
public record PaymentRequestCartContents
{
    /// <summary>
    /// Supported payment methods.
    /// </summary>
    [JsonPropertyName("method_data")]
    public required IReadOnlyList<PaymentMethodData> MethodData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Financial details of the transaction.
    /// </summary>
    [JsonPropertyName("details")]
    public required PaymentDetailsInitPaymentRequestCartContents Details
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public Options? Options { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shipping_address")]
    public ShippingAddress? ShippingAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentRequestCartContents? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MethodData.ValueEquals(other.MethodData)
            && Details.ValueEquals(other.Details)
            && Options.ValueEquals(other.Options)
            && ShippingAddress.ValueEquals(other.ShippingAddress)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MethodData);
        hash.AddValue(Details);
        hash.AddValue(Options);
        hash.AddValue(ShippingAddress);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
