using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Contracts.Interfaces;

public interface IQueryExecutionService
{
    Task<QueryResult> ExecuteSqlAsync(string sql, CancellationToken ct = default);
    Task<QueryResult> ExecuteSqlWithFailFastAsync(string sql, CancellationToken ct = default);
    Task<QueryResult> ExecuteSqlWithTransactionAsync(string sql, CancellationToken ct = default);
}
