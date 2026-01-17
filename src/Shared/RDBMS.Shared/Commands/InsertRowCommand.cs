using MediatR;

using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Commands;

public record InsertRowCommand(
    string TableName,
    List<List<object>> Rows

) : IRequest<QueryResult>;
