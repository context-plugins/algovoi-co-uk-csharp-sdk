using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecipientKybStatus>))]
public sealed class RecipientKybStatus : OpenStringEnum<RecipientKybStatus>
{
    private RecipientKybStatus(string value) : base(value)
    {
    }

    public static readonly RecipientKybStatus Unknown = new("unknown");

    public static readonly RecipientKybStatus Trial = new("trial");

    public static readonly RecipientKybStatus Approved = new("approved");

    public static readonly RecipientKybStatus Rejected = new("rejected");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onTrial,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Trial => onTrial(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown, Action onTrial, Action onApproved, Action onRejected, Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Trial) onTrial();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
