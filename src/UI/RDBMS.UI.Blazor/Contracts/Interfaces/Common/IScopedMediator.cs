using MediatR;

using RDBMS.Shared.Dtos;

namespace RDBMS.UI.Blazor.Contracts.Interfaces.Common;

public interface IScopedMediator
{
    Task<QueryResult> SendAsync<TResponse>(
        IRequest<QueryResult> request, CancellationToken ct = default);
}
