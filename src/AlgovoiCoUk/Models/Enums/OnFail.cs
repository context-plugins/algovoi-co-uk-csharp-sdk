using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OnFail>))]
public sealed class OnFail : OpenStringEnum<OnFail>
{
    private OnFail(string value) : base(value)
    {
    }

    public static readonly OnFail Cancel = new("cancel");

    public static readonly OnFail PastDue = new("past_due");

    public TResult Match<TResult>(Func<TResult> onCancel, Func<TResult> onPastDue, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cancel => onCancel(),
            _ when this == PastDue => onPastDue(),
            _ => otherwise(Value)
        };

    public void Match(Action onCancel, Action onPastDue, Action<string> otherwise)
    {
        if (this == Cancel) onCancel();
        else if (this == PastDue) onPastDue();
        else otherwise(Value);
    }
}
