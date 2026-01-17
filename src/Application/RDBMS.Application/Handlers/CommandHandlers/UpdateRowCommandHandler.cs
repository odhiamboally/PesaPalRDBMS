using MediatR;

using RDBMS.Application.Extensions;
using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Domain.Entities;
using RDBMS.Domain.Enums;
using RDBMS.Shared.Commands;
using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Handlers.CommandHandlers;

internal sealed class UpdateRowCommandHandler(IDatabase _db) : IRequestHandler<UpdateRowCommand, QueryResult>
{
    public async Task<QueryResult> Handle(UpdateRowCommand request, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.TableName))
                throw new ArgumentException("Table name is required.");

            var table = await _db.GetTableAsync(request.TableName);

            // Validate update columns exist
            foreach (var colName in request.Updates.Keys)
            {
                if (!table.Columns.Any(c => c.Name == colName))
                    throw new ArgumentException($"Column '{colName}' does not exist in table '{request.TableName}'.");
            }

            // Convert update values to correct types
            var typedUpdates = new Row();
            foreach (var kvp in request.Updates)
            {
                var col = table.Columns.First(c => c.Name == kvp.Key);
                typedUpdates[col.Name] = col.Type switch
                {
                    ColumnType.Int => ApplicationExtensions.ParseAsInt(kvp.Value, col.Name),
                    ColumnType.Text => kvp.Value?.ToString() ?? "",
                    _ => throw new InvalidOperationException($"Unsupported column type: {col.Type}")
                };
            }

            var affectedRows = await _db.UpdateWithCountAsync(
                request.TableName,
                typedUpdates,
                request.WhereColumn,
                request.WhereValue);

            return new QueryResult
            {
                IsSuccess = true,
                Message = $"{affectedRows} row(s) updated.",
                Data = [new RowResult(new Dictionary<string, object?> { ["Status"] = "Success" })],
                Columns = ["Status"]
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
