using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Locked = new("locked");

    public static readonly Status PendingUserConfirmation = new("pending_user_confirmation");

    public TResult Match<TResult>(Func<TResult> onLocked,
        Func<TResult> onPendingUserConfirmation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Locked => onLocked(),
            _ when this == PendingUserConfirmation => onPendingUserConfirmation(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocked, Action onPendingUserConfirmation, Action<string> otherwise)
    {
        if (this == Locked) onLocked();
        else if (this == PendingUserConfirmation) onPendingUserConfirmation();
        else otherwise(Value);
    }
}
