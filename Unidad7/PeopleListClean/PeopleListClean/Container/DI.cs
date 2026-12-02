using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;
using Application.UseCases;
using Data.Repositories;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    public static class DI
    {
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            // Registrar repositorios concretos
            services.AddScoped<IPeopleRepository, PeopleRepository>();

            // Registrar casos de uso
            services.AddScoped<IPeopleListUseCase, PeopleListUseCase>();

            return services;
        }
    }
}