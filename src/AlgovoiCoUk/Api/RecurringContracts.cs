using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AlgovoiCoUk.Core;
using AlgovoiCoUk.Core.Authentication;
using AlgovoiCoUk.Core.ErrorResponse;
using AlgovoiCoUk.Core.Exceptions;
using AlgovoiCoUk.Core.Request;
using AlgovoiCoUk.Core.Response;

namespace AlgovoiCoUk.Api;

public sealed class RecurringContracts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal RecurringContracts(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Compiled TEAL bytecode for the Algorand SpendingCapVault v1 contract
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the compiled approval + clear TEAL programs for the hosted-auth
    /// page to construct and sign the vault-deploy ApplicationCreate transaction.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetAlgorandSpendingCapVaultV1V1RecurringContractsAlgorandSpendingCapVaultV1Get(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/recurring/contracts/algorand/spending_cap_vault_v1"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
