using MediatR;

using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Shared.Dtos;
using RDBMS.Shared.Queries;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Handlers.QueryHandlers;


public class JoinQueryHandler(IDatabase _db) : IRequestHandler<JoinQuery, QueryResult>
{
    public async Task<QueryResult> Handle(JoinQuery request, CancellationToken ct)
    {
        try
        {
            var rows = await _db.JoinAsync(
                request.LeftTable,
                request.RightTable,
                request.LeftJoinColumn,
                request.RightJoinColumn,
                request.SelectedColumns);

            var mappedRows = rows.Select(r => new RowResult(r)).ToList();

            return new QueryResult
            {
                IsSuccess = true,
                Data = mappedRows,
                Columns = request.SelectedColumns
            };
        }
        catch (Exception ex)
        {
            return new QueryResult
            {
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }
}