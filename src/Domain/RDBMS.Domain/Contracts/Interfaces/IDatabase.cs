using RDBMS.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Domain.Contracts.Interfaces;

public interface IDatabase
{
    Task<bool> CreateTableAsync(string name, List<Column> columns);
    Task<Table> GetTableAsync(string name);

    Task InsertAsync(string tableName, Row row);
    Task<int> InsertManyAsync(string tableName, List<Row> rows);
    Task<List<Row>> SelectAsync(
        string tableName, 
        List<string>? columns = null, 
        string? whereColumn = null, 
        object? whereValue = null
    );

    Task<List<Row>> JoinAsync(
        string leftTable, string rightTable,
        string joinLeftColumn, string joinRightColumn,
        List<string>? selectColumns = null
    );

    Task<bool> UpdateAsync(string tableName, Row updatedValues, string whereColumn, object whereValue);
    Task<int> UpdateWithCountAsync(string tableName, Row updatedValues, string whereColumn, object whereValue);
    Task<int> DeleteAsync(string tableName, string whereColumn, object whereValue);


    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();

}
