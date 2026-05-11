using Autofac;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Persistence.Contexts;
using LibraFlow.Persistence.Repositories;

using LibraFlow.Persistence.Seeder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.DependencyResolvers.Autofac;

public class AutofacPersistenceModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(c =>
            {
                var configuration = c.Resolve<IConfiguration>();
                var optionsBuilder = new DbContextOptionsBuilder<LibraFlowDbContext>();
                optionsBuilder.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
                return new LibraFlowDbContext(optionsBuilder.Options);
            })
            .AsSelf()
            .InstancePerLifetimeScope();

        builder.Register(c => c.Resolve<LibraFlowDbContext>())
            .As<IUnitOfWork>()
            .InstancePerLifetimeScope();

        builder.RegisterType<UserRepository>().As<IUserRepository>().InstancePerLifetimeScope();
        builder.RegisterType<GroupRepository>().As<IGroupRepository>().InstancePerLifetimeScope();
        builder.RegisterType<GroupPermissionRepository>().As<IGroupPermissionRepository>().InstancePerLifetimeScope();
        builder.RegisterType<UserGroupRepository>().As<IUserGroupRepository>().InstancePerLifetimeScope();
        builder.RegisterType<UserLoginLogRepository>().As<IUserLoginLogRepository>().InstancePerLifetimeScope();
        builder.RegisterType<RefreshTokenRepository>().As<IRefreshTokenRepository>().InstancePerLifetimeScope();
        builder.RegisterType<BookRepository>().As<IBookRepository>().InstancePerLifetimeScope();
        builder.RegisterType<AuthorRepository>().As<IAuthorRepository>().InstancePerLifetimeScope();
        builder.RegisterType<CategoryRepository>().As<ICategoryRepository>().InstancePerLifetimeScope();
        builder.RegisterType<LoanRepository>().As<ILoanRepository>().InstancePerLifetimeScope();
        builder.RegisterType<FineRepository>().As<IFineRepository>().InstancePerLifetimeScope();
        builder.RegisterType<SupportTicketRepository>().As<ISupportTicketRepository>().InstancePerLifetimeScope();

        builder.RegisterType<ClaimSeeder>().AsSelf().InstancePerLifetimeScope();
        builder.RegisterType<SeederStarter>().As<IStartable>().SingleInstance();
    }
}
