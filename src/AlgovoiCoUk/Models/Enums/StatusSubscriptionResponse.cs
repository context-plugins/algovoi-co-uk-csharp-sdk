using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusSubscriptionResponse>))]
public sealed class StatusSubscriptionResponse : OpenStringEnum<StatusSubscriptionResponse>
{
    private StatusSubscriptionResponse(string value) : base(value)
    {
    }

    public static readonly StatusSubscriptionResponse Active = new("active");

    public static readonly StatusSubscriptionResponse PastDue = new("past_due");

    public static readonly StatusSubscriptionResponse Paused = new("paused");

    public static readonly StatusSubscriptionResponse Cancelled = new("cancelled");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onPastDue,
        Func<TResult> onPaused,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == PastDue => onPastDue(),
            _ when this == Paused => onPaused(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPastDue, Action onPaused, Action onCancelled, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == PastDue) onPastDue();
        else if (this == Paused) onPaused();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
