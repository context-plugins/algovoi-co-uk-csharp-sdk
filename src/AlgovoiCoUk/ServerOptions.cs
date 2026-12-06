using AlgovoiCoUk.Servers;

namespace AlgovoiCoUk;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAlgoVoiAgentTrustBenchDiscoveryApiOptions DefaultAlgoVoiAgentTrustBenchDiscoveryApi { get; set; } = new();
}
