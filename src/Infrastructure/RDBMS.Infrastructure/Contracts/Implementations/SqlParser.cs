using MediatR;

using RDBMS.Application.Contracts.Interfaces;
using RDBMS.Domain.Entities;
using RDBMS.Domain.Enums;
using RDBMS.Shared.Commands;
using RDBMS.Shared.Dtos;
using RDBMS.Shared.Queries;

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace RDBMS.Infrastructure.Contracts.Implementations;

internal sealed class SqlParser : ISqlParser
{
    public IRequest<QueryResult> Parse(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
            throw new ArgumentException("SQL command cannot be null or empty.");

        // Strip comments (-- ...)
        var cleanSql = Regex.Replace(sql, @"--.*$", "", RegexOptions.Multiline).Trim();

        if (string.IsNullOrWhiteSpace(cleanSql))
            throw new ArgumentException("No valid command after comment removal.");

        if (cleanSql.StartsWith("CREATE TABLE", StringComparison.OrdinalIgnoreCase))
            return ParseCreateTable(cleanSql);

        if (cleanSql.StartsWith("INSERT INTO", StringComparison.OrdinalIgnoreCase))
            return ParseInsert(cleanSql);

        if (cleanSql.StartsWith("UPDATE", StringComparison.OrdinalIgnoreCase))
            return ParseUpdate(cleanSql);

        if (cleanSql.StartsWith("DELETE FROM", StringComparison.OrdinalIgnoreCase))
            return ParseDelete(cleanSql);

        if (cleanSql.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            return ParseSelectOrJoin(cleanSql);

        throw new NotSupportedException(
            $"Unsupported command: '{cleanSql}'. " +
            $"Supported: CREATE, INSERT, UPDATE, DELETE, SELECT.");
    }

    private static CreateTableCommand ParseCreateTable(string sql)
    {
        var match = Regex.Match(sql,
            @"CREATE\s+TABLE\s+(\w+)\s*\((.+)\)",
            RegexOptions.IgnoreCase);

        if (!match.Success)
            throw new ArgumentException("Invalid CREATE TABLE syntax. Use: CREATE TABLE name (col1 TYPE [PK|UNIQUE], col2 TYPE, ...)");

        var tableName = match.Groups[1].Value;
        var colsDef = match.Groups[2].Value.Split(',');
        var columns = new List<ColumnDefinition>();

        foreach (var colDef in colsDef)
        {
            var parts = colDef.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
                throw new ArgumentException($"Invalid column definition: '{colDef}'");

            var name = parts[0];
            var typeStr = parts[1].ToUpperInvariant();
            var type = typeStr switch
            {
                "INT" => "INT",
                "TEXT" => "TEXT",
                _ => throw new ArgumentException($"Unsupported column type: '{typeStr}'. Use INT or TEXT.")
            };

            var isPk = parts.Skip(2).Any(p => p.Equals("PK", StringComparison.OrdinalIgnoreCase));
            var isUnique = parts.Skip(2).Any(p => p.Equals("UNIQUE", StringComparison.OrdinalIgnoreCase));

            columns.Add(new ColumnDefinition(name, type, isPk, isUnique));
        }

        return new CreateTableCommand(tableName, columns);
    }

    private static InsertRowCommand ParseInsert(string sql)
    {
        // Match: INSERT INTO table_name VALUES (v1,v2), (v3,v4), ...
        var match = Regex.Match(sql,
            @"INSERT\s+INTO\s+(\w+)\s+VALUES\s+(.+)",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);

        if (!match.Success)
            throw new ArgumentException("Invalid INSERT syntax. Use: INSERT INTO table VALUES (val1, val2), ...");

        var tableName = match.Groups[1].Value;
        var valuesPart = match.Groups[2].Value.Trim();

        // Extract all (...) groups
        var rowMatches = Regex.Matches(valuesPart, @"\(([^)]*)\)");

        if (rowMatches.Count == 0)
            throw new ArgumentException("No values found in INSERT statement.");

        var allRows = new List<List<object>>();

        foreach (Match rowMatch in rowMatches)
        {
            var rowContent = rowMatch.Groups[1].Value; // content inside ()
            var values = ParseValues(rowContent);       // e.g., "1, 'Alice'" → ["1", "Alice"]
            allRows.Add(values);
        }

        return new InsertRowCommand(tableName, allRows);
    }

    private static UpdateRowCommand ParseUpdate(string sql)
    {
        var match = Regex.Match(sql,
            @"UPDATE\s+(\w+)\s+SET\s+(.+?)\s+WHERE\s+(\w+)\s*=\s*(.+)",
            RegexOptions.IgnoreCase);

        if (!match.Success)
            throw new ArgumentException("Invalid UPDATE syntax. Use: UPDATE table SET col1=val1, col2='val2' WHERE id=1");

        var tableName = match.Groups[1].Value;
        var setClause = match.Groups[2].Value;
        var whereColumn = match.Groups[3].Value;
        var whereValue = ParseLiteral(match.Groups[4].Value.Trim());

        var updates = new Dictionary<string, object>();
        foreach (var assignment in setClause.Split(','))
        {
            var parts = assignment.Trim().Split('=', 2);
            if (parts.Length != 2)
                throw new ArgumentException($"Invalid SET clause: '{assignment}'");

            var col = parts[0].Trim();
            var val = ParseLiteral(parts[1].Trim());
            updates[col] = val;
        }

        return new UpdateRowCommand(tableName, updates, whereColumn, whereValue);
    }

    private static DeleteRowsCommand ParseDelete(string sql)
    {
        var match = Regex.Match(sql,
            @"DELETE\s+FROM\s+(\w+)\s+WHERE\s+(\w+)\s*=\s*(.+)",
            RegexOptions.IgnoreCase);

        if (!match.Success)
            throw new ArgumentException("Invalid DELETE syntax. Use: DELETE FROM table WHERE id=1");

        var tableName = match.Groups[1].Value;
        var whereColumn = match.Groups[2].Value;
        var whereValue = ParseLiteral(match.Groups[3].Value.Trim());

        return new DeleteRowsCommand(tableName, whereColumn, whereValue);
    }

    private static IRequest<QueryResult> ParseSelectOrJoin(string sql)
    {
        if (sql.Contains("JOIN", StringComparison.OrdinalIgnoreCase))
            return ParseMultiTableSelect(sql);
        else
            return ParseSelect(sql);
    }

    private static JoinQuery ParseJoin(string sql)
    {
        // Supports: SELECT t1.a, t2.b FROM table1 t1 JOIN table2 t2 ON t1.id = t2.t1_id
        var match = Regex.Match(sql,
            @"SELECT\s+(.+?)\s+FROM\s+(\w+)(?:\s+\w+)?\s+JOIN\s+(\w+)(?:\s+\w+)?\s+ON\s+(\w+)\.(\w+)\s*=\s*(\w+)\.(\w+)",
            RegexOptions.IgnoreCase | RegexOptions.Multiline);

        if (!match.Success)
            throw new ArgumentException("Invalid JOIN syntax. Use: SELECT cols FROM t1 JOIN t2 ON t1.col = t2.col");

        var columns = match.Groups[1].Value.Split(',').Select(c => c.Trim()).ToList();
        var leftTable = match.Groups[2].Value;
        var rightTable = match.Groups[3].Value;
        var leftCol = match.Groups[5].Value;   // t1.col
        var rightCol = match.Groups[7].Value;  // t2.col

        return new JoinQuery(leftTable, rightTable, leftCol, rightCol, columns);
    }

    private static MultiTableQuery ParseMultiTableSelect(string sql)
    {
        // Extract SELECT columns
        var selectMatch = Regex.Match(sql, @"SELECT\s+(.+?)\s+FROM", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        if (!selectMatch.Success)
            throw new ArgumentException("Invalid SELECT syntax.");

        var selectedColumns = selectMatch.Groups[1].Value
            .Split(',')
            .Select(c => c.Trim())
            .ToList();

        // Extract base table (after FROM)
        var fromMatch = Regex.Match(sql, @"FROM\s+(\w+)", RegexOptions.IgnoreCase);
        if (!fromMatch.Success)
            throw new ArgumentException("Missing FROM clause.");

        var tables = new List<string> { fromMatch.Groups[1].Value };
        var joins = new List<JoinCondition>();

        // Extract all JOIN clauses
        var joinMatches = Regex.Matches(sql,
            @"JOIN\s+(\w+)\s+ON\s+(\w+)\.(\w+)\s*=\s*(\w+)\.(\w+)",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);

        foreach (Match jm in joinMatches)
        {
            var rightTable = jm.Groups[1].Value;
            var leftTable = jm.Groups[2].Value;
            var leftCol = jm.Groups[3].Value;
            var rightTableAlias = jm.Groups[4].Value;
            var rightCol = jm.Groups[5].Value;

            tables.Add(rightTable);
            joins.Add(new JoinCondition(leftTable, leftCol, rightTable, rightCol));
        }

        if (joins.Count == 0)
            throw new ArgumentException("Multi-table query requires at least one JOIN.");

        return new MultiTableQuery([.. tables.Distinct()], joins, selectedColumns);
    }

    private static SelectQuery ParseSelect(string sql)
    {
        var match = Regex.Match(sql,
            @"SELECT\s+(.+?)\s+FROM\s+(\w+)(?:\s+WHERE\s+(\w+)\s*=\s*(.+))?",
            RegexOptions.IgnoreCase);

        if (!match.Success)
            throw new ArgumentException("Invalid SELECT syntax. Use: SELECT * FROM table [WHERE col=val]");

        var colsPart = match.Groups[1].Value.Trim();
        var tableName = match.Groups[2].Value;
        var whereColumn = match.Groups[3].Success ? match.Groups[3].Value : null;
        var whereValue = match.Groups[4].Success ? ParseLiteral(match.Groups[4].Value.Trim()) : null;

        var columns = colsPart == "*" ? null : colsPart.Split(',').Select(c => c.Trim()).ToList();

        return new SelectQuery(tableName, columns, whereColumn, whereValue);
    }


    

    private static List<object> ParseValues(string valuesStr)
    {
        var values = new List<object>();
        var current = "";
        bool inString = false;

        foreach (char c in valuesStr)
        {
            if (c == '\'' && !inString) { inString = true; continue; }
            if (c == '\'' && inString) { inString = false; continue; }
            if (c == ',' && !inString)
            {
                values.Add(ParseLiteral(current.Trim()));
                current = "";
                continue;
            }
            current += c;
        }

        if (!string.IsNullOrEmpty(current))
            values.Add(ParseLiteral(current.Trim()));

        return values;
    }

    private static object ParseLiteral(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;

        // Handle quoted strings
        if (s.StartsWith("'") && s.EndsWith("'"))
            return s.Trim('\'');

        // Try parsing as int
        if (int.TryParse(s, out var i))
            return i;

        // Otherwise treat as string
        return s;
    }

    

}
