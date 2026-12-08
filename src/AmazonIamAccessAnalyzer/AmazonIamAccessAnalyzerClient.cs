using System.Net.Http;
using AmazonIamAccessAnalyzer.Api;
using AmazonIamAccessAnalyzer.Core;
using AmazonIamAccessAnalyzer.Core.Configuration;
using AmazonIamAccessAnalyzer.Core.Logging;
using AmazonIamAccessAnalyzer.Core.Models;

namespace AmazonIamAccessAnalyzer;

/// <summary>
/// Generated from AWS's published Smithy model for Access Analyzer. 4 operation(s).
/// </summary>
public sealed class AmazonIamAccessAnalyzerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIamAccessAnalyzerClient(HttpClient httpClient, AmazonIamAccessAnalyzerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIamAccessAnalyzerClient/2019-11-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-11-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_IAM_ACCESS_ANALYZER_LOG"),
            "AmazonIamAccessAnalyzerClient",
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
        _auth = new AuthSchemes(options);
    }

    public AccessPreviewApi AccessPreviewApi => field ??= new AccessPreviewApi(_rawClient, _server, _auth);

    public AnalyzedResourceApi AnalyzedResourceApi => field ??= new AnalyzedResourceApi(_rawClient, _server, _auth);

    public Analyzer Analyzer => field ??= new Analyzer(_rawClient, _server, _auth);

    public ArchiveRule ArchiveRule => field ??= new ArchiveRule(_rawClient, _server, _auth);

    public FindingApi FindingApi => field ??= new FindingApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policy Policy => field ??= new Policy(_rawClient, _server, _auth);

    public Resource Resource => field ??= new Resource(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
