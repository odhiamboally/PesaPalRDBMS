using MediatR;

using RDBMS.Shared.Dtos;
using RDBMS.UI.Blazor.Contracts.Interfaces.Common;

namespace RDBMS.UI.Blazor.Contracts.Implementations.Common;

public class ScopedMediator(IServiceScopeFactory scopeFactory) : IScopedMediator
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

    public async Task<QueryResult> SendAsync<TResponse>(
        IRequest<QueryResult> request, CancellationToken ct = default)
        
    {
        // Every call gets its own clean DbContext/UnitOfWork
        using var scope = _scopeFactory.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ScopedMediator>>();

        try
        {
            return await sender.Send(request, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Command {Command} failed", request.GetType().Name);
            throw;
        }
    }
}
