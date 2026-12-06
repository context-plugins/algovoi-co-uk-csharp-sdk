using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Customers;

/// <summary>
/// The inputs of the CreateCustomerEndpointV1CustomersPost operation.
/// </summary>
public sealed record CreateCustomerEndpointV1CustomersPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required CustomerCreate Body { get; init; }
}
