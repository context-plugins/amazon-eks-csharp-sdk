using System.Threading;
using System.Threading.Tasks;
using AmazonEks.Core.Models;

namespace AmazonEks.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
