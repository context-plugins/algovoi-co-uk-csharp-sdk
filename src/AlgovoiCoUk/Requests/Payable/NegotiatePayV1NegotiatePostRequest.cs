using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Payable;

/// <summary>
/// The inputs of the NegotiatePayV1NegotiatePost operation.
/// </summary>
public sealed record NegotiatePayV1NegotiatePostRequest
{
    public required NegotiateRequest Body { get; init; }
}
