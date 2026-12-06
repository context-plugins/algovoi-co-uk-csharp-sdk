using System;
using System.Text.Json.Serialization;
using AlgovoiCoUk.Core.Enum;

namespace AlgovoiCoUk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Verdict>))]
public sealed class Verdict : OpenStringEnum<Verdict>
{
    private Verdict(string value) : base(value)
    {
    }

    public static readonly Verdict Allow = new("allow");

    public static readonly Verdict Block = new("block");

    public static readonly Verdict Flag = new("flag");

    public TResult Match<TResult>(Func<TResult> onAllow,
        Func<TResult> onBlock,
        Func<TResult> onFlag,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Block => onBlock(),
            _ when this == Flag => onFlag(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onBlock, Action onFlag, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Block) onBlock();
        else if (this == Flag) onFlag();
        else otherwise(Value);
    }
}
