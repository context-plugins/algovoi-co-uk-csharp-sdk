using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Servers;

namespace AlgovoiCoUk;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAlgoVoiAgentTrustBenchDiscoveryApi(string path) =>
        _options.DefaultAlgoVoiAgentTrustBenchDiscoveryApi.Resolve(_environment, path);
}
