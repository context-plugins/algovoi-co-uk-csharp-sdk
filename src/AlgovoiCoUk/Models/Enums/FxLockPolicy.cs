using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FxLockPolicy>))]
public sealed class FxLockPolicy : OpenStringEnum<FxLockPolicy>
{
    private FxLockPolicy(string value) : base(value)
    {
    }

    public static readonly FxLockPolicy Send = new("send");

    public static readonly FxLockPolicy Payment = new("payment");

    public TResult Match<TResult>(Func<TResult> onSend, Func<TResult> onPayment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Send => onSend(),
            _ when this == Payment => onPayment(),
            _ => otherwise(Value)
        };

    public void Match(Action onSend, Action onPayment, Action<string> otherwise)
    {
        if (this == Send) onSend();
        else if (this == Payment) onPayment();
        else otherwise(Value);
    }
}
