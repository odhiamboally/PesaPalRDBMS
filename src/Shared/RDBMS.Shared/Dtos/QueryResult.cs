using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Dtos;

public class QueryResult
{
    public List<RowResult> Data { get; set; } = [];
    public List<string> Columns { get; set; } = [];
    public string Message { get; set; } = "";
    public bool IsSuccess { get; set; } = true;
}