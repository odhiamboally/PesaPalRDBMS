using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Application.Extensions;

internal static class ApplicationExtensions
{
    public static int ParseAsInt(object value, string columnName)
    {
        return value switch
        {
            int i => i,
            string s when int.TryParse(s, out var i) => i,
            _ => throw new ArgumentException($"Cannot convert '{value}' to INT for column '{columnName}'.")
        };
    }
}
