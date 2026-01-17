using MediatR;

using RDBMS.Application.Contracts.Interfaces;
using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Shared.Contracts.Interfaces;
using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace RDBMS.Application.Contracts.Implementations;

internal sealed class QueryExecutionService(
    ISqlParser _parser, 
    IDatabase _db,
    ISender _sender

) : IQueryExecutionService
{
    public async Task<QueryResult> ExecuteSqlAsync(string sql, CancellationToken ct)
    {
        var request = _parser.Parse(sql);
        var result = _sender.Send(request, ct);

        return (QueryResult)await result;
    }

    public async Task<QueryResult> ExecuteSqlWithFailFastAsync(string sql, CancellationToken ct)
    {
        QueryResult finalResult = new();

        var statements = ParseStatements(sql);
        if (!statements.Any())
            return new QueryResult { IsSuccess = false, Message = "No valid commands found." };

        // Don't allow partial execution
        foreach (var stmt in statements)
        {
            var result = await _sender.Send(_parser.Parse(stmt), ct);
            if (!result.IsSuccess)
                return result; // Stop immediately on first error
        }

        return finalResult; // Last result
    }

    public async Task<QueryResult> ExecuteSqlWithTransactionAsync(string sql, CancellationToken ct)
    {
        var statements = ParseStatements(sql); // split + clean comments
        if (!statements.Any())
            return new QueryResult { IsSuccess = false, Message = "No valid commands found." };

        _db.BeginTransaction();
        try
        {
            QueryResult finalResult = new();

            foreach (var stmt in statements)
            {
                var request = _parser.Parse(stmt);
                finalResult = await _sender.Send(request, ct);

                if (!finalResult.IsSuccess)
                    throw new Exception(finalResult.Message); // Trigger rollback
            }

            _db.CommitTransaction();
            return finalResult;
        }
        catch
        {
            _db.RollbackTransaction();
            throw; // Re-throw to let caller handle
        }
    }

    private static List<string> ParseStatements(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
            return [];

        // Strip comments (-- ...)
        var cleanSql = Regex.Replace(sql, @"--.*$", "", RegexOptions.Multiline).Trim();
        if (string.IsNullOrWhiteSpace(cleanSql))
            return [];

        // Split by semicolon and clean
        return cleanSql.Split(';', StringSplitOptions.RemoveEmptyEntries)
                      .Select(s => s.Trim())
                      .Where(s => !string.IsNullOrEmpty(s))
                      .ToList();
    }

}
