using System.Net.Http;

namespace AlgovoiCoUk.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
