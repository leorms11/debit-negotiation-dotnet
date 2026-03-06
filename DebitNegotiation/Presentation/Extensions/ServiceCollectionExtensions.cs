using FluentValidation;
using Microsoft.EntityFrameworkCore;
using DebitNegotiation.Infrastructure.Data;
using DebitNegotiation.Domain.Interfaces.Repositories;
using DebitNegotiation.Domain.Interfaces.Services;
using DebitNegotiation.Infrastructure.Repositories;
using DebitNegotiation.Application.Services;
using DebitNegotiation.Application.Mappers;
using DebitNegotiation.Application.Validators;
using DebitNegotiation.Presentation.Middleware;
using Scalar.AspNetCore;

namespace DebitNegotiation.Presentation.Extensions;

/// <summary>
/// Extensões para registrar serviços no DI container
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra todos os serviços da aplicação
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Entity Framework Core
        services.AddDbContext<DebitNegotiationDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        // Repositórios
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDebitRepository, DebitRepository>();
        services.AddScoped<INegotiationRepository, NegotiationRepository>();

        // Serviços
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IDebitService, DebitService>();
        services.AddScoped<INegotiationService, NegotiationService>();

        // AutoMapper
        services.AddAutoMapper(typeof(UserMappingProfile).Assembly);

        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();

        return services;
    }

    /// <summary>
    /// Configura middleware e endpoints da aplicação
    /// </summary>
    public static WebApplication UseApplicationMiddleware(this WebApplication app)
    {
        // Middleware de tratamento de erros
        app.UseMiddleware<ErrorHandlingMiddleware>();

        // HTTPS redirection
        app.UseHttpsRedirection();

        // OpenAPI/Swagger
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        // Autorização (mesmo sem autenticação, deixar configurado)
        app.UseAuthorization();

        return app;
    }
}
