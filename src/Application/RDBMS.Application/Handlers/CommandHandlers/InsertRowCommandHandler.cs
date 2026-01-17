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

internal sealed class InsertRowCommandHandler(IDatabase _db) : IRequestHandler<InsertRowCommand, QueryResult>
{
    public async Task<QueryResult> Handle(InsertRowCommand command, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(command.TableName))
                throw new ArgumentException("Table name is required.");

            var table = await _db.GetTableAsync(command.TableName);

            var allRows = new List<Row>();
            foreach (var rawRow in command.Rows)
            {
                // Convert raw values → typed Row (reuse your existing logic)
                var row = new Row();
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    var col = table.Columns[i];

                    var rawValue = rawRow[i];

                    row[col.Name] = col.Type switch
                    {
                        ColumnType.Int => ApplicationExtensions.ParseAsInt(rawValue, col.Name),
                        ColumnType.Text => rawValue?.ToString() ?? "",
                        _ => throw new ArgumentException($"Unsupported type: {col.Type}")
                    };
                }
                allRows.Add(row);
            }

            var insertedCount = await _db.InsertManyAsync(command.TableName, allRows);

            return new QueryResult
            {
                IsSuccess = true,
                Message = $"{insertedCount} row(s) inserted.",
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
