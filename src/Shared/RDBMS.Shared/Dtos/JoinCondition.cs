using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Dtos;

public record JoinCondition(string LeftTable, string LeftColumn, string RightTable, string RightColumn);
