using MediatR;

using RDBMS.Shared.Dtos;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Contracts.Interfaces;

public interface ISqlParser
{
    IRequest<QueryResult> Parse(string sql);

}
