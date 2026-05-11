using Autofac;
using Microsoft.Extensions.Logging;

namespace LibraFlow.Persistence.Seeder;

public class SeederStarter : IStartable
{
    private readonly ILifetimeScope _scope;

    public SeederStarter(ILifetimeScope scope)
    {
        _scope = scope;
    }

    public void Start()
    {
        using var scope = _scope.BeginLifetimeScope();
        var logger = scope.Resolve<ILogger<SeederStarter>>();

        try
        {
            var claimSeeder = scope.Resolve<ClaimSeeder>();
            claimSeeder.SeedAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during seeder execution");
        }
    }
}
