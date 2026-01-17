using MediatR;

using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Queries;

public record SelectQuery(
    string TableName,
    List<string>? Columns = null,
    string? WhereColumn = null,
    object? WhereValue = null
    
) : IRequest<QueryResult>;


