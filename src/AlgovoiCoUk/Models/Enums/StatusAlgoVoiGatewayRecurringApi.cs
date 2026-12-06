using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAlgoVoiGatewayRecurringApi>))]
public sealed class StatusAlgoVoiGatewayRecurringApi : OpenStringEnum<StatusAlgoVoiGatewayRecurringApi>
{
    private StatusAlgoVoiGatewayRecurringApi(string value) : base(value)
    {
    }

    public static readonly StatusAlgoVoiGatewayRecurringApi Pending = new("pending");

    public static readonly StatusAlgoVoiGatewayRecurringApi Active = new("active");

    public static readonly StatusAlgoVoiGatewayRecurringApi Depleted = new("depleted");

    public static readonly StatusAlgoVoiGatewayRecurringApi Revoked = new("revoked");

    public static readonly StatusAlgoVoiGatewayRecurringApi Paused = new("paused");

    public static readonly StatusAlgoVoiGatewayRecurringApi Errored = new("errored");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onDepleted,
        Func<TResult> onRevoked,
        Func<TResult> onPaused,
        Func<TResult> onErrored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Depleted => onDepleted(),
            _ when this == Revoked => onRevoked(),
            _ when this == Paused => onPaused(),
            _ when this == Errored => onErrored(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActive,
        Action onDepleted,
        Action onRevoked,
        Action onPaused,
        Action onErrored,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Depleted) onDepleted();
        else if (this == Revoked) onRevoked();
        else if (this == Paused) onPaused();
        else if (this == Errored) onErrored();
        else otherwise(Value);
    }
}
