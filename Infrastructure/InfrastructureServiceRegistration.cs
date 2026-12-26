using Application.Interfaces;
using Application.Repositories;
using Common.Core.Base;
using Domain.UserAggregate;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MySqlConnection");
            services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(
                 connectionString,
                   ServerVersion.AutoDetect(connectionString)
                )
            );
            services.AddIdentity<ApplicationUser, ApplicationRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();


            services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
            services.AddScoped<IMoveRepository, MoveRepository>();
            services.AddScoped<IMoveTargetRepository, MoveTargetRepository>();
            services.AddScoped<IPokemonGenerationRepository, PokemonGenerationRepository>();
            services.AddScoped<IPokemonMoveRepository, PokemonMoveRepository>();
            services.AddScoped<IPokemonSpecieRepository, PokemonSpecieRepository>();
            services.AddScoped<IPokemonTypeRepository, PokemonTypeRepository>();
            services.AddScoped<IStatChangeRepository, StatChangeRepository>();
            services.AddScoped<ITypeDamageRepository, TypeDamageRepository>();
            services.AddScoped<ITypeRepository, TypeRepository>();
            services.AddScoped<ITeamRepository, TeamRepository>();
            services.AddScoped<ITeamPokemonRepository, TeamPokemonRepository>();
            services.AddScoped<ITeamPokemonMoveRepository, TeamPokemonMoveRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();


            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<ITokenService, TokenService>();
            return services;
        }
    }
}
