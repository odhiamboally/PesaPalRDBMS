using MudBlazor.Services;

using RDBMS.UI.Blazor.Contracts.Implementations.Common;
using RDBMS.UI.Blazor.Contracts.Implementations.Services;
using RDBMS.UI.Blazor.Contracts.Interfaces.Common;
using RDBMS.UI.Blazor.Contracts.Interfaces.Services;


namespace RDBMS.UI.Blazor.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddUIServices(this IServiceCollection services, IConfiguration configuration)
    {
        try
        {
            services.AddMudServices();

            services.AddScoped<IScopedMediator, ScopedMediator>();
            services.AddScoped<IRdbmsService, RdbmsService>();

            return services;
        }
        catch (Exception)
        {
            throw;
        }

    }
}
