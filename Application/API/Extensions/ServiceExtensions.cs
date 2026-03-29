using Application.Application.Handlers;
using Application.Application.Interfaces;
using Application.Infrastructure.Data;
using Application.Infrastructure.Repositories;
using Application.Shared.Services;

namespace Application.API.Extensions
{
    //Dependency Injection Mapping
    public static class ServiceExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<DbConnectionFactory>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<AuthHandler>();
            services.AddScoped<JwtService>();
        }
    }
}
