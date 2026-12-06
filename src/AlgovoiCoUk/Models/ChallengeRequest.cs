using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AlgovoiCoUk.Models;

/// <summary>
/// Tenant-agnostic. Wallet alone is the identity for Recurr customer auth.
/// <para>
/// Per-chain address shapes:
///   - EVM (Base, Tempo, etc.):  0x + 40 hex chars   (42 total)
///   - Algorand / VOI:           base32 with checksum (58 total)
///   - Solana:                   base58 (32-44 chars)
///   - Stellar:                  G... StrKey (56 total)
///   - Hedera:                   shard.realm.num    (&gt;= 6 chars, e.g. ``0.0.0``)
/// </para>
/// </summary>
public record ChallengeRequest
{
    [JsonPropertyName("chain")]
    [StringLength(64, MinimumLength = 3)]
    public required string Chain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("wallet_address")]
    [StringLength(128, MinimumLength = 6)]
    public required string WalletAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
