using LibraFlow.Domain.Entities.Authors;
using LibraFlow.Domain.Entities.Auths;
using LibraFlow.Domain.Entities.Books;
using LibraFlow.Domain.Entities.Categories;
using LibraFlow.Domain.Entities.Fines;
using LibraFlow.Domain.Entities.Loans;
using LibraFlow.Domain.Entities.SupportTickets;
using LibraFlow.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Contexts;

public class LibraFlowDbContext : BaseContext, IUnitOfWork
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Group> Groups { get; set; } = null!;
    public DbSet<GroupPermission> GroupPermissions { get; set; } = null!;
    public DbSet<UserGroup> UserGroups { get; set; } = null!;
    public DbSet<UserLoginLog> UserLoginLogs { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;
    public DbSet<Fine> Fines { get; set; } = null!;
    public DbSet<SupportTicket> SupportTickets { get; set; } = null!;

    public LibraFlowDbContext(DbContextOptions<LibraFlowDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraFlowDbContext).Assembly);
    }
}
