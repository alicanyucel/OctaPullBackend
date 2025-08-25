using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NTierArchitecture.DataAccess.Context;
using NTierArchitecture.DataAccess.Repositories;
using NTierArchitecture.DataAccess.Services;
using NTierArchitecture.Entities.Models;
using NTierArchitecture.Entities.Repositories;
using NTierArchitecture.Entities.Services;
using Scrutor;

namespace NTierArchitecture.DataAccess;
public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("SqlServer");
        services.AddDbContext<ApplicationDbContext>(opt =>
        {
            opt.UseSqlServer(connectionString);
        });
        services.AddIdentityCore<AppUser>(cfr=>
        {
            cfr.Password.RequireNonAlphanumeric = false;
        }).AddEntityFrameworkStores<ApplicationDbContext>();


        services.AddScoped<IUnitOfWork>(sv=> sv.GetRequiredService<ApplicationDbContext>());

        services.Scan(selector => selector
            .FromAssemblies(
                typeof(DependencyInjection).Assembly)
            .AddClasses(publicOnly: false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsMatchingInterface()
            .WithScopedLifetime());

        services.AddHostedService<MeetStartEmailScheduler>();
        services.AddSingleton<IMeetStartEmailScheduler>(sp => (MeetStartEmailScheduler)sp.GetServices<IHostedService>().First(s => s is MeetStartEmailScheduler));
        
        return services;
    }
}
