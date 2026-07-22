using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BayiPortal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // TODO: DbContext (MSSQL), ASP.NET Core Identity, Redis distributed cache,
        // IDealerAuthorizationScopeService (recursive CTE), IEmailSender (Graph API),
        // IMediaStorage (S3/MinIO) kayıtları burada yapılacak.
        return services;
    }
}
