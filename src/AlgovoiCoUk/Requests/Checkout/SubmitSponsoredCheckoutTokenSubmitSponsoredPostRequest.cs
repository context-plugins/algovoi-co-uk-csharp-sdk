using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the SubmitSponsoredCheckoutTokenSubmitSponsoredPost operation.
/// </summary>
public sealed record SubmitSponsoredCheckoutTokenSubmitSponsoredPostRequest
{
    public required string Token { get; init; }

    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
