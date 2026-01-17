using RDBMS.Shared.Dtos;
using RDBMS.UI.Blazor.Contracts.Interfaces.Common;
using RDBMS.UI.Blazor.Contracts.Interfaces.Services;

using System.Net.ServerSentEvents;

namespace RDBMS.UI.Blazor.Contracts.Implementations.Services;

internal sealed class RdbmsService(IScopedMediator _scopedMediator) : IRdbmsService
{
    public async Task<QueryResult> ExecuteAsync(string sql)
    {
        throw new NotImplementedException(nameof(_scopedMediator));
    }
}
