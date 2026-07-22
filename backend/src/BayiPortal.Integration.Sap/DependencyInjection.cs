using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BayiPortal.Integration.Sap;

public static class DependencyInjection
{
    public static IServiceCollection AddSapIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        // TODO: SAP REST/RFC client'ları (Polly retry policy ile), outbox background worker,
        // SAC (BW API) client kayıtları burada yapılacak.
        return services;
    }
}
