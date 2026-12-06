using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models.AnyOf;
using AlgovoiCoUk.Models.Enums;

namespace AlgovoiCoUk.Models;

public record SubscriptionInvoiceResponse
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("subscription_id")]
    public required Guid SubscriptionId { get; init; }

    [JsonPropertyName("amount_minor_at_send")]
    public required int AmountMinorAtSend { get; init; }

    [JsonPropertyName("currency_at_send")]
    public required string CurrencyAtSend
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fx_rate_at_send")]
    public required FxRateAtSend FxRateAtSend
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("crypto_amount_microunits_expected")]
    public required int CryptoAmountMicrounitsExpected { get; init; }

    [JsonPropertyName("due_at")]
    public required DateTimeOffset DueAt { get; init; }

    [JsonPropertyName("payment_link_token")]
    public required PaymentLinkToken PaymentLinkToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("link_sent_at")]
    public required LinkSentAt LinkSentAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("paid_at")]
    public required PaidAt PaidAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("paid_amount_microunits")]
    public required PaidAmountMicrounits PaidAmountMicrounits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("paid_tx_id")]
    public required PaidTxId PaidTxId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusAlgoVoiGatewayRecurrApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("attempts")]
    public required int Attempts { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
