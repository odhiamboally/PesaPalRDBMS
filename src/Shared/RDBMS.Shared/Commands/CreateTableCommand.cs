using MediatR;

using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Commands;

public record CreateTableCommand(
    string TableName,
    List<ColumnDefinition> Columns) : IRequest<QueryResult>;
