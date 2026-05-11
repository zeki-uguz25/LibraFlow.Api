using LibraFlow.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace LibraFlow.Persistence.Factory;

public class LibraFlowDbContextFactory : IDesignTimeDbContextFactory<LibraFlowDbContext>
{
    public LibraFlowDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        var apiPath = Path.GetFullPath(Path.Combine(basePath, "..", "LibraFlow.Api"));
        if (!Directory.Exists(apiPath))
            apiPath = basePath;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiPath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Database=libraflow;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<LibraFlowDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new LibraFlowDbContext(optionsBuilder.Options);
    }
}
