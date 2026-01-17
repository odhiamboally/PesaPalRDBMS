using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using RDBMS.Application.Contracts.Implementations;
using RDBMS.Application.Contracts.Interfaces;
using RDBMS.Shared.Contracts.Interfaces;

using System;
using System.Collections.Generic;
using System.Text;

using static RDBMS.Shared.Configuration.AppSettings;

namespace RDBMS.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration? configuration = null)
    {
        try
        {
            services.AddOptions();

            ConfigureMediatR(services, configuration);

            services.AddScoped<IQueryExecutionService, QueryExecutionService>();

            return services;
        }
        catch (Exception)
        {
            throw;
        }

    }

    private static void ConfigureMediatR(IServiceCollection services, IConfiguration? configuration = null)
    {
        try
        {
            var assembly = typeof(DependencyInjection).Assembly;

            services.AddMediatR(cfg =>
            {
                
                cfg.RegisterServicesFromAssembly(assembly);
            });

            services.AddScoped<IQueryExecutionService, QueryExecutionService>();

        }
        catch (Exception)
        {
            throw;
        }

    }



}