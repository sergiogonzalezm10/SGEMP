using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces.Misiones;
using Application.UseCases.MisionesUseCases;
using Data.DataSources;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    public static class DI
    {
        public static IServiceCollection AddContainer(this IServiceCollection services)
        {
            services.AddScoped<MisionesDataSource>();
            services.AddScoped<IMisionesRepository, MisionesRepository>();
            services.AddScoped<IGetMisionesUseCase, GetMisionesUseCase>();
            services.AddScoped<IGetMisionPorIdUseCase, GetMisionPorIdUseCase>();

            return services;
        }
    }
}
