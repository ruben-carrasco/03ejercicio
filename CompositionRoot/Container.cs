using Data.Repositories;
using Domain.Repositories;
using Domain.UseCases;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompositionRoot
{
    public static class Container
    {
        public static IServiceCollection AddDependencies(this IServiceCollection services)
        {
            // Repositorios
            services.AddScoped<IPersonaRepository, PersonaRepository>();
            services.AddScoped<IDepartamentoRepository, DepartamentoRepository>();

            // Casos de uso
            services.AddScoped<IPersonaUseCase, PersonaUseCase>();
            services.AddScoped<IDepartamentoUseCase, DepartamentoUseCase>();

            return services;
        }
    }
}
