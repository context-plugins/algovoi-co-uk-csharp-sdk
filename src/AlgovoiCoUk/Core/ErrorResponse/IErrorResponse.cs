using System.Threading;
using System.Threading.Tasks;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
