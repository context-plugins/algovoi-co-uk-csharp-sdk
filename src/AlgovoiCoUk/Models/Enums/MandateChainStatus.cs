using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MandateChainStatus>))]
public sealed class MandateChainStatus : OpenStringEnum<MandateChainStatus>
{
    private MandateChainStatus(string value) : base(value)
    {
    }

    public static readonly MandateChainStatus IntentAccepted = new("intent_accepted");

    public static readonly MandateChainStatus CartLocked = new("cart_locked");

    public static readonly MandateChainStatus PendingUserConfirmation = new("pending_user_confirmation");

    public static readonly MandateChainStatus PaymentInitiated = new("payment_initiated");

    public static readonly MandateChainStatus Confirmed = new("confirmed");

    public static readonly MandateChainStatus Expired = new("expired");

    public static readonly MandateChainStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onIntentAccepted,
        Func<TResult> onCartLocked,
        Func<TResult> onPendingUserConfirmation,
        Func<TResult> onPaymentInitiated,
        Func<TResult> onConfirmed,
        Func<TResult> onExpired,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IntentAccepted => onIntentAccepted(),
            _ when this == CartLocked => onCartLocked(),
            _ when this == PendingUserConfirmation => onPendingUserConfirmation(),
            _ when this == PaymentInitiated => onPaymentInitiated(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Expired => onExpired(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onIntentAccepted,
        Action onCartLocked,
        Action onPendingUserConfirmation,
        Action onPaymentInitiated,
        Action onConfirmed,
        Action onExpired,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == IntentAccepted) onIntentAccepted();
        else if (this == CartLocked) onCartLocked();
        else if (this == PendingUserConfirmation) onPendingUserConfirmation();
        else if (this == PaymentInitiated) onPaymentInitiated();
        else if (this == Confirmed) onConfirmed();
        else if (this == Expired) onExpired();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
