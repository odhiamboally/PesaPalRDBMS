using MediatR;

using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Commands;

public record DeleteRowsCommand(
    string TableName, 
    string WhereColumn, 
    object WhereValue

) : IRequest<QueryResult>;
