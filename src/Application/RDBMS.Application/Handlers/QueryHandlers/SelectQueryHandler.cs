using MediatR;

using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Domain.Entities;
using RDBMS.Shared.Dtos;
using RDBMS.Shared.Queries;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Handlers.QueryHandlers;

public class SelectQueryHandler(IDatabase _db) : IRequestHandler<SelectQuery, QueryResult>
{
    public async Task<QueryResult> Handle(SelectQuery request, CancellationToken ct)
    {
        try
        {
            var rows = await _db.SelectAsync(request.TableName, request.Columns, request.WhereColumn, request.WhereValue);

            // Map Domain.Row → Shared.RowResult
            var mappedRows = rows.Select(r => new RowResult(new(r))).ToList();

            var table = await _db.GetTableAsync(request.TableName);
            var tableCulumns = table.Columns.Select(c => c.Name).ToList();

            var columns = request.Columns ?? tableCulumns;

            return new QueryResult
            {
                IsSuccess = true,
                Data = mappedRows,
                Columns = columns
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