using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk.Servers;

public class DefaultAlgoVoiAgentTrustBenchDiscoveryApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://agent-trust-bench.algovoi.co.uk";
    }
}
