using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAlgoVoiGatewayRecurrApi>))]
public sealed class StatusAlgoVoiGatewayRecurrApi : OpenStringEnum<StatusAlgoVoiGatewayRecurrApi>
{
    private StatusAlgoVoiGatewayRecurrApi(string value) : base(value)
    {
    }

    public static readonly StatusAlgoVoiGatewayRecurrApi Pending = new("pending");

    public static readonly StatusAlgoVoiGatewayRecurrApi Paid = new("paid");

    public static readonly StatusAlgoVoiGatewayRecurrApi Missed = new("missed");

    public static readonly StatusAlgoVoiGatewayRecurrApi Retrying = new("retrying");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onPaid,
        Func<TResult> onMissed,
        Func<TResult> onRetrying,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Paid => onPaid(),
            _ when this == Missed => onMissed(),
            _ when this == Retrying => onRetrying(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onPaid, Action onMissed, Action onRetrying, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Paid) onPaid();
        else if (this == Missed) onMissed();
        else if (this == Retrying) onRetrying();
        else otherwise(Value);
    }
}
