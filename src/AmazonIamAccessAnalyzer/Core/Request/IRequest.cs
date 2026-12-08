using System.Net.Http;

namespace AmazonIamAccessAnalyzer.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
