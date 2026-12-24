using Application.Behaviours;
using Application.Configurations;
using Application.Interfaces;
using Application.Proxies.Pokemon;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationServiceRegistration).Assembly));
            //services.AddTransient<ExceptionHandlingMiddleware>();
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            services.AddTransient<TrailingSlashHandler>();
            services.AddRefitClient<IPokemonAPI>()
                .ConfigureHttpClient((provider, client) =>
                {
                    client.BaseAddress = new Uri(provider.GetRequiredService<IOptions<APIPokemonConfig>>().Value.UrlPokemon);
                    client.Timeout = TimeSpan.FromSeconds(30);
                })
                .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
                {
                    AutomaticDecompression = DecompressionMethods.All
                })
                .AddHttpMessageHandler<TrailingSlashHandler>();
            services.AddTransient<IPokemonListProxy, PokemonListProxy>();
            services.AddTransient<IPokemonProxy, PokemonProxy>();
            return services;
        }
    }
}
