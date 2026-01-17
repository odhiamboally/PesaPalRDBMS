using MediatR;

using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Shared.Commands;
using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Handlers.CommandHandlers;

internal sealed class DeleteRowsCommandHandler(IDatabase _db) : IRequestHandler<DeleteRowsCommand, QueryResult>
{
    public async Task<QueryResult> Handle(DeleteRowsCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var deletedCount = await _db.DeleteAsync(
                request.TableName,
                request.WhereColumn,
                request.WhereValue);

            return new QueryResult
            {
                IsSuccess = true,
                Message = $"{deletedCount} row(s) deleted.",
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
