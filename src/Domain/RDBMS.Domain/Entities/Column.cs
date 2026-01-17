
using RDBMS.Domain.Enums;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Domain.Entities;
public class Column(string name, ColumnType type, bool isPrimaryKey = false, bool isUnique = false)
{
    public string Name { get; } = name;
    public ColumnType Type { get; } = type;
    public bool IsPrimaryKey { get; } = isPrimaryKey;
    public bool IsUnique { get; } = isUnique;
}
