using MediatR;

using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Shared.Dtos;
using RDBMS.Shared.Queries;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Handlers.QueryHandlers;

public class MultiTableQueryHandler(IDatabase _db) : IRequestHandler<MultiTableQuery, QueryResult>
{
    public async Task<QueryResult> Handle(MultiTableQuery query, CancellationToken cancellationToken)
    {
		try
		{
            if (query.Joins.Count == 0)
                throw new ArgumentException("At least one JOIN required.");

            // For now, only support 1 JOIN (2 tables)
            if (query.Joins.Count == 1)
            {
                var join = query.Joins[0];
                var rows = await _db.JoinAsync(
                    join.LeftTable,
                    join.RightTable,
                    join.LeftColumn,
                    join.RightColumn,
                    query.SelectedColumns);

                var mappedRows = rows.Select(r => new RowResult(r)).ToList();

                return new QueryResult
                {
                    IsSuccess = true,
                    Data = mappedRows,
                    Columns = query.SelectedColumns
                };
            }

            // TODO: Future: support chain joins (3+ tables)
            throw new NotSupportedException("Multi-table JOINs (>2 tables) not yet implemented.");
        }
		catch (Exception)
		{

			throw;
		}
    }
}
