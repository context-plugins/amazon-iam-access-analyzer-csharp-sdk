using AmazonIamAccessAnalyzer.Core;
using AmazonIamAccessAnalyzer.Core.Authentication;
using AmazonIamAccessAnalyzer.Core.Authentication.ApiKey;

namespace AmazonIamAccessAnalyzer;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonIamAccessAnalyzerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_IAM_ACCESS_ANALYZER_SIGV4"));
    }
}
