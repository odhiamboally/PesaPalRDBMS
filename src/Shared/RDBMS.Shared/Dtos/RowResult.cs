using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Shared.Dtos;

public record RowResult(Dictionary<string, object?> Values);

