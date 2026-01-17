using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Dtos;

public record ColumnDefinition(
    string Name,
    string Type, // "INT", "TEXT"
    bool IsPrimaryKey = false,
    bool IsUnique = false);
