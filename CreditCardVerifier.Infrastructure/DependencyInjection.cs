using CreditCardVerifier.Application.Abstractions;
using CreditCardVerifier.Infrastructure.Messaging;
using CreditCardVerifier.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CreditCardVerifier.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'SqlServer' not configured.");
        }

        services.AddDbContext<CardsDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));
        services.AddScoped<ICardRepository, CardRepository>();

        var enableRabbitMq = bool.TryParse(configuration["RabbitMQ:Enabled"], out var enabled) && enabled;
        
        if (enableRabbitMq)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<CardRegisteredConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitHost = configuration["RabbitMQ:Host"] ?? "localhost";
                    var rabbitUser = configuration["RabbitMQ:Username"] ?? "guest";
                    var rabbitPass = configuration["RabbitMQ:Password"] ?? "guest";

                    cfg.Host(rabbitHost, "/", h =>
                    {
                        h.Username(rabbitUser);
                        h.Password(rabbitPass);
                    });

                    cfg.ConfigureEndpoints(context);
                });
            });

            services.AddScoped<ICardEventsPublisher, MassTransitCardEventsPublisher>();
        }
        else
        {
            services.AddScoped<ICardEventsPublisher, NoOpCardEventsPublisher>();
        }

        return services;
    }
}
