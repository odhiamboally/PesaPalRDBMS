using MediatR;

using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Queries;

public record MultiTableQuery(
    List<string> Tables,
    List<JoinCondition> Joins,
    List<string> SelectedColumns

) : IRequest<QueryResult>;
