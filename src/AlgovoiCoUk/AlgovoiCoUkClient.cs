using System.Net.Http;
using AlgovoiCoUk.Api;
using AlgovoiCoUk.Core;
using AlgovoiCoUk.Core.Configuration;
using AlgovoiCoUk.Core.Logging;
using AlgovoiCoUk.Core.Models;

namespace AlgovoiCoUk;

/// <summary>
/// Operations tagged A2a across 2 of this provider's published API definitions: algovoi-co-uk-clinic-openapi.json, algovoi-co-uk-gateway-openapi.json. Each path carries the servers of the definition it was published in.
/// </summary>
public sealed class AlgovoiCoUkClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    public AlgovoiCoUkClient(HttpClient httpClient, AlgovoiCoUkClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AlgovoiCoUkClient/1.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ALGOVOI_CO_UK_LOG"),
            "AlgovoiCoUkClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
    }

    public WellKnown WellKnown => field ??= new WellKnown(_rawClient, _server);

    public A2A A2A => field ??= new A2A(_rawClient, _server);

    public AlgoVoiAuditVerifier AlgoVoiAuditVerifier => field ??= new AlgoVoiAuditVerifier(_rawClient, _server);

    public AlgoVoiVerifiableCommsAgent AlgoVoiVerifiableCommsAgent =>
        field ??= new AlgoVoiVerifiableCommsAgent(_rawClient, _server);

    public Ap2 Ap2 => field ??= new Ap2(_rawClient, _server);

    public Checkout Checkout => field ??= new Checkout(_rawClient, _server);

    public Compliance Compliance => field ??= new Compliance(_rawClient, _server);

    public Customers Customers => field ??= new Customers(_rawClient, _server);

    /// <summary>
    /// Resource discovery and manifest endpoints
    /// </summary>
    public Discovery Discovery => field ??= new Discovery(_rawClient, _server);

    public Health Health => field ??= new Health(_rawClient, _server);

    /// <summary>
    /// Service metadata and health
    /// </summary>
    public Meta Meta => field ??= new Meta(_rawClient, _server);

    public PaymentLinks PaymentLinks => field ??= new PaymentLinks(_rawClient, _server);

    public Payouts Payouts => field ??= new Payouts(_rawClient, _server);

    /// <summary>
    /// Payable and free bench profiles
    /// </summary>
    public Profiles Profiles => field ??= new Profiles(_rawClient, _server);

    public Public Public => field ??= new Public(_rawClient, _server);

    public Resources Resources => field ??= new Resources(_rawClient, _server);

    public Signup Signup => field ??= new Signup(_rawClient, _server);

    public Subscriptions Subscriptions => field ??= new Subscriptions(_rawClient, _server);

    public Verify Verify => field ??= new Verify(_rawClient, _server);

    public X402 X402 => field ??= new X402(_rawClient, _server);

    public AgentAuth AgentAuth => field ??= new AgentAuth(_rawClient, _server);

    public AtbLicense AtbLicense => field ??= new AtbLicense(_rawClient, _server);

    public Bazaar Bazaar => field ??= new Bazaar(_rawClient, _server);

    public Mandate Mandate => field ??= new Mandate(_rawClient, _server);

    public MandatePortal MandatePortal => field ??= new MandatePortal(_rawClient, _server);

    public MeshFederation MeshFederation => field ??= new MeshFederation(_rawClient, _server);

    public Mpp Mpp => field ??= new Mpp(_rawClient, _server);

    public Payable Payable => field ??= new Payable(_rawClient, _server);

    public PayableA2A PayableA2A => field ??= new PayableA2A(_rawClient, _server);

    public PayableIdentity PayableIdentity => field ??= new PayableIdentity(_rawClient, _server);

    public PublicResource PublicResource => field ??= new PublicResource(_rawClient, _server);

    public Recurr Recurr => field ??= new Recurr(_rawClient, _server);

    public RecurrPublic RecurrPublic => field ??= new RecurrPublic(_rawClient, _server);

    public Recurring Recurring => field ??= new Recurring(_rawClient, _server);

    public RecurringContracts RecurringContracts => field ??= new RecurringContracts(_rawClient, _server);

    public RecurringHostedAuth RecurringHostedAuth => field ??= new RecurringHostedAuth(_rawClient, _server);

    public SuiteStore SuiteStore => field ??= new SuiteStore(_rawClient, _server);

    public X402Protected X402Protected => field ??= new X402Protected(_rawClient, _server);
}
