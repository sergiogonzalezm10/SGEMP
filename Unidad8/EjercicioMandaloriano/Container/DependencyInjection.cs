using Application.UseCases.Clases;
using Application.UseCases.Interfaces;
using Data.DataSources;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Container;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<MisionesDataSource>();
        services.AddSingleton<IMisionesRepository, MisionesRepository>();
        services.AddScoped<IGetMisionesUseCase, GetMisionesUseCase>();
        services.AddScoped<IGetMisionPorIdUseCase, GetMisionPorIdUseCase>();
        services.AddScoped<IGetMisionesYDetalles, GetMisionesYDetallesUseCase>();

        return services;
    }
}
