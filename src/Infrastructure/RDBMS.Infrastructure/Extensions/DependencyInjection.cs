using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using RDBMS.Application.Contracts.Interfaces;
using RDBMS.Domain.Contracts.Interfaces;
using RDBMS.Infrastructure.Contracts.Implementations;

using System;
using System.Collections.Generic;
using System.Text;

namespace RDBMS.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration? configuration = null)
    {
        try
        {
            services.AddScoped<ISqlParser, SqlParser>();
            services.AddScoped<IDatabase, Database>();

            return services;
        }
        catch (Exception)
        {
            throw;
        }

    }
}
