// Repl/Program.cs
using MediatR;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using RDBMS.Application.Contracts.Interfaces;
using RDBMS.Application.Extensions;
using RDBMS.Infrastructure.Extensions;
using RDBMS.Shared.Contracts.Interfaces;
using RDBMS.Shared.Dtos;


var assembly = typeof(Program).Assembly;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureLogging(logging =>
    {
        logging.AddFilter(
            "LuckyPennySoftware.MediatR.License",
            LogLevel.None);
    })
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationServices(context.Configuration);
        services.AddInfrastructureServices(context.Configuration);
    })
    .Build();

using var scope = host.Services.CreateScope();

var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
var queryExecutor = scope.ServiceProvider.GetRequiredService<IQueryExecutionService>();



Console.WriteLine("PesaPal RDBMS REPL — type SQL commands. Type 'exit' to quit.");
Console.WriteLine("Supports: CREATE, INSERT (multi-row), SELECT (with JOIN), UPDATE, DELETE.");
Console.WriteLine();

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input)) continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    try
    {
        var result = await queryExecutor.ExecuteSqlAsync(input!);

        if (!result.IsSuccess)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {result.Message}");
            Console.ResetColor();
        }
        else
        {
            if (result.Data.Any() && result.Columns.Any())
            {
                PrintTable(result);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(result.Message);
                Console.ResetColor();
            }
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Unexpected error: {ex.Message}");
        Console.ResetColor();
    }

    Console.WriteLine(); 
}

Console.WriteLine("Goodbye!");

static void PrintTable(QueryResult result)
{
    if (!result.Data.Any())
    {
        Console.WriteLine("(0 rows returned)");
        return;
    }

    // Header
    Console.WriteLine("\n" + string.Join(" | ", result.Columns));
    Console.WriteLine(new string('-', Math.Max(40, result.Columns.Sum(c => c.Length + 3))));

    // Rows
    foreach (var row in result.Data)
    {
        var values = result.Columns.Select(col =>
        {
            var value = row.Values.TryGetValue(col, out var v) ? v?.ToString() : "NULL";
            return value ?? "NULL";
        });
        Console.WriteLine(string.Join(" | ", values));
    }

    Console.WriteLine($"\n({result.Data.Count} row(s) returned)\n");
}