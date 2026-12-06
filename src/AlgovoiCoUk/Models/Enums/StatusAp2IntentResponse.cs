using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAp2IntentResponse>))]
public sealed class StatusAp2IntentResponse : OpenStringEnum<StatusAp2IntentResponse>
{
    private StatusAp2IntentResponse(string value) : base(value)
    {
    }

    public static readonly StatusAp2IntentResponse Accepted = new("accepted");

    public TResult Match<TResult>(Func<TResult> onAccepted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accepted => onAccepted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccepted, Action<string> otherwise)
    {
        if (this == Accepted) onAccepted();
        else otherwise(Value);
    }
}
