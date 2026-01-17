using MediatR;

using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Domain.Entities;
using RDBMS.Domain.Enums;
using RDBMS.Shared.Commands;
using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Handlers.CommandHandlers;

internal sealed class CreateTableCommandHandler(IDatabase _db) : IRequestHandler<CreateTableCommand, QueryResult>
{
    public async Task<QueryResult> Handle(CreateTableCommand request, CancellationToken ct)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(request.TableName))
                throw new ArgumentException("Table name cannot be null or empty.");

            if (request.Columns == null || !request.Columns.Any())
                throw new ArgumentException("At least one column must be defined.");

            // Convert Shared.ColumnDefinition → Domain.Column
            var domainColumns = new List<Column>();
            foreach (var colDef in request.Columns)
            {
                if (string.IsNullOrWhiteSpace(colDef.Name))
                    throw new ArgumentException("Column name cannot be null or empty.");

                var columnType = colDef.Type.ToUpperInvariant() switch
                {
                    "INT" => ColumnType.Int,
                    "TEXT" => ColumnType.Text,
                    _ => throw new ArgumentException($"Unsupported column type: '{colDef.Type}'. Use INT or TEXT.")
                };

                domainColumns.Add(new Column(
                    name: colDef.Name,
                    type: columnType,
                    isPrimaryKey: colDef.IsPrimaryKey,
                    isUnique: colDef.IsUnique
                ));
            }

            // Execute
            await _db.CreateTableAsync(request.TableName, domainColumns);

            return new QueryResult
            {
                IsSuccess = true,
                Message = $"Table '{request.TableName}' created successfully.",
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
