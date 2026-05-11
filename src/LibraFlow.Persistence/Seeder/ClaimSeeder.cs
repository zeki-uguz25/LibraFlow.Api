using LibraFlow.Domain.Entities.Auths;
using LibraFlow.Domain.Entities.Users;
using LibraFlow.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OpenCrafter.Core.Security;

namespace LibraFlow.Persistence.Seeder;

public class ClaimSeeder
{
    private readonly LibraFlowDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<ClaimSeeder> _logger;

    public ClaimSeeder(LibraFlowDbContext dbContext, IPasswordHasher passwordHasher, ILogger<ClaimSeeder> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);
        await SeedGroupsAsync(cancellationToken);
        await SeedUsersAsync(cancellationToken);
    }

    private async Task SeedGroupsAsync(CancellationToken cancellationToken)
    {
        var claimsJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData", "claims.json");
        if (!File.Exists(claimsJsonPath))
        {
            _logger.LogWarning("claims.json not found at {Path}", claimsJsonPath);
            return;
        }

        var json = await File.ReadAllTextAsync(claimsJsonPath, cancellationToken);
        var seedGroups = JsonConvert.DeserializeObject<List<SeedGroupModel>>(json);
        if (seedGroups == null) return;

        foreach (var seedGroup in seedGroups)
        {
            var existingGroup = await _dbContext.Groups
                .Include(g => g.GroupPermissions)
                .FirstOrDefaultAsync(g => g.Code == seedGroup.Code, cancellationToken);

            if (existingGroup == null)
            {
                var group = new Group
                {
                    Code = seedGroup.Code,
                    IsSystemRole = seedGroup.IsSystemRole,
                    Name = seedGroup.Name
                };
                _dbContext.Groups.Add(group);
                await _dbContext.SaveChangesAsync(cancellationToken);

                foreach (var permCode in seedGroup.GroupPermissions)
                {
                    _dbContext.GroupPermissions.Add(new GroupPermission
                    {
                        GroupId = group.Id,
                        PermissionCode = permCode
                    });
                }
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Seeded group: {Code}", seedGroup.Code);
            }
        }
    }

    private async Task SeedUsersAsync(CancellationToken cancellationToken)
    {
        var usersJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData", "users.json");
        if (!File.Exists(usersJsonPath))
        {
            _logger.LogWarning("users.json not found at {Path}", usersJsonPath);
            return;
        }

        var json = await File.ReadAllTextAsync(usersJsonPath, cancellationToken);
        var seedUsers = JsonConvert.DeserializeObject<List<SeedUserModel>>(json);
        if (seedUsers == null) return;

        foreach (var seedUser in seedUsers)
        {
            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == seedUser.Email, cancellationToken);
            if (existingUser == null)
            {
                var (hash, salt) = _passwordHasher.HashPassword(seedUser.Password);
                var user = new User
                {
                    Email = seedUser.Email,
                    FirstName = seedUser.FirstName,
                    LastName = seedUser.LastName,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    EmailConfirmed = true
                };
                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync(cancellationToken);

                foreach (var groupCode in seedUser.UserGroups)
                {
                    var group = await _dbContext.Groups.FirstOrDefaultAsync(g => g.Code == groupCode, cancellationToken);
                    if (group != null)
                    {
                        _dbContext.UserGroups.Add(new UserGroup
                        {
                            UserId = user.Id,
                            GroupId = group.Id
                        });
                    }
                }
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Seeded user: {Email}", seedUser.Email);
            }
        }
    }

    private class SeedGroupModel
    {
        public string Code { get; set; } = string.Empty;
        public bool IsSystemRole { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> GroupPermissions { get; set; } = new();
    }

    private class SeedUserModel
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<string> UserGroups { get; set; } = new();
    }
}
