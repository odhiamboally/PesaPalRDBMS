using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Infrastructure.Contracts.Implementations;

internal sealed class Database() : IDatabase
{

    private Dictionary<string, Table> _tables = [];
    private Dictionary<string, Table>? _snapshot = [];
    

    public async Task<bool> CreateTableAsync(string name, List<Column> columns)
    {
        try
        {
            if (_tables.ContainsKey(name))
                throw new InvalidOperationException("Table already exists");

            _tables[name] = new Table(name, columns);

            return true;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<Table> GetTableAsync(string name)
    {
        try
        {
            return _tables.TryGetValue(name, out var table) ? table : throw new KeyNotFoundException();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task InsertAsync(string tableName, Row row)
    {
        try
        {
            var table = await GetTableAsync(tableName);
            table.Insert(row); // This throws on constraint violation
        }
        catch (Exception)
        {

            throw;
        }
        
    }

    public async Task<int> InsertManyAsync(string tableName, List<Row> rows)
    {
        try
        {
            var table = await GetTableAsync(tableName);
            return table.InsertMany(rows);
        }
        catch (Exception)
        {

            throw;
        }
    }

    // Very basic SELECT with optional WHERE (equality only)
    public async Task<List<Row>> SelectAsync(
        string tableName, 
        List<string>? columns, 
        string? whereColumn, 
        object? whereValue
    )
    {
        try
        {
            var table = await GetTableAsync(tableName);
            var filtered = whereColumn != null
                ? table.Rows.Where(r => r.TryGetValue(whereColumn, out var v) && Equals(v, whereValue)).ToList()
                : table.Rows.ToList();

            if (columns == null) return filtered;

            return [.. filtered.Select(row =>
            {
                var projected = new Row();
                foreach (var col in columns)
                    projected[col] = row[col];
                return projected;
            })];
        }
        catch (Exception)
        {
            throw;
        }
    }

    // Simple equi-JOIN (two _tables only, equality on one column)
    public async Task<List<Row>> JoinAsync(
        string leftTable, 
        string rightTable, 
        string joinLeftColumn, 
        string joinRightColumn, 
        List<string>? selectColumns
    )
    {
        try
        {
            var leftTask = GetTableAsync(leftTable);
            var rightTask = GetTableAsync(rightTable);

            await Task.WhenAll(leftTask, rightTask);

            var left = await leftTask;
            var right = await rightTask;

            var result = new List<Row>();

            foreach (var lRow in left.Rows)
            {
                if (!lRow.TryGetValue(joinLeftColumn, out var joinVal)) continue;

                foreach (var rRow in right.Rows)
                {
                    if (rRow.TryGetValue(joinRightColumn, out var rVal) && Equals(joinVal, rVal))
                    {
                        var merged = new Row();
                        foreach (var kv in lRow) merged[$"{leftTable}.{kv.Key}"] = kv.Value;
                        foreach (var kv in rRow) merged[$"{rightTable}.{kv.Key}"] = kv.Value;
                        result.Add(merged);
                    }
                }
            }

            if (selectColumns != null)
            {
                result = [.. result.Select(r =>
                {
                    var proj = new Row();
                    foreach (var col in selectColumns)
                        proj[col] = r[col];
                    return proj;

                })];
            }

            return result;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<bool> UpdateAsync(string tableName, Row updatedValues, string whereColumn, object whereValue)
    {
        try
        {
            var table = await GetTableAsync(tableName);
            if (table == null)
                return false;

            table.Update(updatedValues, whereColumn, whereValue);

            return true;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<int> UpdateWithCountAsync(string tableName, Row updatedValues, string whereColumn, object whereValue)
    {
        try
        {
            var table = await GetTableAsync(tableName);
            return table.UpdateWithCount(updatedValues, whereColumn, whereValue);
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<int> DeleteAsync(string tableName, string whereColumn, object whereValue)
    {
        try
        {
            var table = await GetTableAsync(tableName);
            if (table == null)
                return 0;

            var result = table.Delete(whereColumn, whereValue);

            return result;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public void BeginTransaction()
    {
        if (_snapshot != null)
            throw new InvalidOperationException("Transaction already in progress.");

        // Deep clone current state
        _snapshot = [];
        foreach (var kvp in _tables)
        {
            _snapshot[kvp.Key] = kvp.Value.Clone(); 
        }
    }

    public void CommitTransaction()
    {
        _snapshot = null;
    }

    public void RollbackTransaction()
    {
        if (_snapshot == null)
            throw new InvalidOperationException("No transaction in progress.");

        _tables.Clear();
        foreach (var kvp in _snapshot)
        {
            _tables[kvp.Key] = kvp.Value;
        }
        _snapshot = null;
    }

    
}
