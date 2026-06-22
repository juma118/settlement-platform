using Microsoft.Extensions.DependencyInjection;
using SettlementPlatform.Application.Features.Ai;
using SettlementPlatform.Application.Features.Auth;
using SettlementPlatform.Application.Features.Documents;
using SettlementPlatform.Application.Features.Properties;
using SettlementPlatform.Application.Features.Transactions;

namespace SettlementPlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<PropertyService>();
        services.AddScoped<TransactionService>();
        services.AddScoped<DocumentService>();
        services.AddScoped<AiService>();
        return services;
    }
}
