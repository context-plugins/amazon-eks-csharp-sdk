using System.Net.Http;

namespace AmazonEks.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
