using MediatR;

using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Queries;

public record JoinQuery(
    string LeftTable,
    string RightTable,
    string LeftJoinColumn,
    string RightJoinColumn,
    List<string> SelectedColumns // e.g., ["users.name", "orders.amount"]

) : IRequest<QueryResult>;

