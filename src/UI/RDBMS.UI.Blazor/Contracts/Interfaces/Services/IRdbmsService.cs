using RDBMS.Shared.Dtos;

namespace RDBMS.UI.Blazor.Contracts.Interfaces.Services;

public interface IRdbmsService
{
    Task<QueryResult> ExecuteAsync(string sql);
}
