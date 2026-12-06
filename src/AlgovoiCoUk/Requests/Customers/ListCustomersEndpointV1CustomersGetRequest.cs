using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Customers;

/// <summary>
/// The inputs of the ListCustomersEndpointV1CustomersGet operation.
/// </summary>
public sealed record ListCustomersEndpointV1CustomersGetRequest
{
    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 50;

    [Minimum(0)]
    public int Offset { get; init; } = 0;

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
