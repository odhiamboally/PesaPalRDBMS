

using RDBMS.Domain.Enums;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Domain.Entities;

public class Table
{
    public string Name { get; }
    public List<Column> Columns { get; }
    private List<Row> _rows = [];
    private HashSet<object?> _primaryKeyValues = [];
    private Dictionary<string, HashSet<object?>> _uniqueIndex = [];

    public IReadOnlyList<Row> Rows => _rows.AsReadOnly();

    public Table(string name, List<Column> columns)
    {
        Name = name;
        Columns = columns;

        // Pre-initialize unique indexes
        foreach (var col in columns.Where(c => c.IsUnique))
            _uniqueIndex[col.Name] = [];
    }

    public Table Clone()
    {
        var newTable = new Table(Name, [.. Columns]);

        // Deep copy rows
        foreach (var row in _rows)
        {
            var newRow = new Row();
            foreach (var kv in row)
                newRow[kv.Key] = kv.Value;

            newTable._rows.Add(newRow);
        }

        // Copy PK and unique indexes
        newTable._primaryKeyValues = [.. _primaryKeyValues];

        foreach (var kvp in _uniqueIndex)
            newTable._uniqueIndex[kvp.Key] = [.. kvp.Value];

        return newTable;
    }

    public void Insert(Row row)
    {
        // Validate schema
        foreach (var col in Columns)
        {
            if (!row.TryGetValue(col.Name, out object? value))
                throw new InvalidOperationException($"Missing column: {col.Name}");

            // Type check
            if (col.Type == ColumnType.Int && value is not int ||
                col.Type == ColumnType.Text && value is not string)
                throw new InvalidOperationException($"Invalid type for {col.Name}");
        }

        // PK constraint
        var pkCol = Columns.FirstOrDefault(c => c.IsPrimaryKey);
        if (pkCol != null)
        {
            var pkValue = row[pkCol.Name];

            if (_primaryKeyValues.Contains(pkValue))
                throw new InvalidOperationException("Duplicate primary key");

            _primaryKeyValues.Add(pkValue);
        }

        // Unique constraints
        foreach (var col in Columns.Where(c => c.IsUnique))
        {
            var val = row[col.Name];

            if (_uniqueIndex[col.Name].Contains(val))
                throw new InvalidOperationException($"Duplicate value in unique column {col.Name}");

            _uniqueIndex[col.Name].Add(val);
        }

        _rows.Add(row);
    }

    public int InsertMany(IEnumerable<Row> rows)
    {
        var count = 0;
        foreach (var row in rows)
        {
            Insert(row); 
            count++;
        }
        return count;
    }

    public void Update(Row updatedValues, string whereColumn, object whereValue)
    {
        var targetRow = _rows.FirstOrDefault(r => r.TryGetValue(whereColumn, out var v) && Equals(v, whereValue));
        if (targetRow == null)
            return; // No match — silent success (like SQL)

        // Validate updated values
        foreach (var kv in updatedValues)
        {
            var colName = kv.Key;
            var newValue = kv.Value;

            var column = Columns.FirstOrDefault(c => c.Name == colName) ?? throw new InvalidOperationException($"Column '{colName}' does not exist.");

            // Type check
            if (column.Type == ColumnType.Int && newValue is not int ||
                column.Type == ColumnType.Text && newValue is not string)
                throw new InvalidOperationException($"Invalid type for column '{colName}'.");

            // PK/Unique constraint check (only if value changes)
            if (Equals(targetRow[colName], newValue))
                continue; // No change - skip constraint check

            // Primary key update? Not allowed in most RDBMS — we’ll disallow it
            if (column.IsPrimaryKey)
                throw new InvalidOperationException("Updating primary key is not allowed.");

            if (column.IsUnique)
            {
                if (_uniqueIndex[colName].Contains(newValue))
                    throw new InvalidOperationException($"Duplicate value in unique column '{colName}'.");

                var oldValue = targetRow[colName];

                _uniqueIndex[colName].Remove(oldValue);

                _uniqueIndex[colName].Add(newValue);
            }

            targetRow[colName] = newValue;
        }
    }

    public int UpdateWithCount(Row updatedValues, string whereColumn, object whereValue)
    {
        var affectedRows = 0;

        // Find ALL matching rows (not just first!)
        var matches = _rows.Where(r => r.TryGetValue(whereColumn, out var v) && Equals(v, whereValue)).ToList();

        foreach (var targetRow in matches)
        {
            // Validate updated values
            foreach (var kv in updatedValues)
            {
                var colName = kv.Key;
                var newValue = kv.Value;

                var column = Columns.FirstOrDefault(c => c.Name == colName)
                    ?? throw new InvalidOperationException($"Column '{colName}' does not exist.");

                // Type check
                if (column.Type == ColumnType.Int && newValue is not int ||
                    column.Type == ColumnType.Text && newValue is not string)
                    throw new InvalidOperationException($"Invalid type for column '{colName}'.");

                // Skip if no change
                if (Equals(targetRow[colName], newValue))
                    continue;

                // PK update not allowed
                if (column.IsPrimaryKey)
                    throw new InvalidOperationException("Updating primary key is not allowed.");

                // Unique constraint check
                if (column.IsUnique)
                {
                    if (_uniqueIndex[colName].Contains(newValue))
                        throw new InvalidOperationException($"Duplicate value in unique column '{colName}'.");

                    var oldValue = targetRow[colName];
                    _uniqueIndex[colName].Remove(oldValue);
                    _uniqueIndex[colName].Add(newValue);
                }

                targetRow[colName] = newValue;
            }
            affectedRows++;
        }

        return affectedRows;
    }

    public int Delete(string whereColumn, object whereValue)
    {
        var toRemove = _rows.Where(r => r.TryGetValue(whereColumn, out var v) && Equals(v, whereValue)).ToList();

        // Remove from unique indexes
        foreach (var row in toRemove)
        {
            // 🔹 Remove from PK set
            var pkCol = Columns.FirstOrDefault(c => c.IsPrimaryKey);
            if (pkCol != null && row.TryGetValue(pkCol.Name, out var pkVal))
            {
                _primaryKeyValues.Remove(pkVal);
            }

            // Remove from unique indexes
            foreach (var col in Columns.Where(c => c.IsUnique))
            {
                if (row.TryGetValue(col.Name, out var val))
                    _uniqueIndex[col.Name].Remove(val);
            }
        }

        // Remove from main list
        foreach (var row in toRemove)
            _rows.Remove(row);

        return toRemove.Count;
    }

    



}
