using Autofac;
using LibraFlow.Application.Abstractions.Services;
using LibraFlow.Infrastructure.Services;
using LibraFlow.Infrastructure.Tokens;
using OpenCrafter.Core.Mailing;
using OpenCrafter.Core.Security;

namespace LibraFlow.Infrastructure.DependencyResolvers.Autofac;

public class AutofacInfrastructureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AuthService>().As<IAuthService>().InstancePerLifetimeScope();
        builder.RegisterType<TokenService>().As<ITokenService>().InstancePerLifetimeScope();
        builder.RegisterType<PasswordHasher>().As<IPasswordHasher>().InstancePerLifetimeScope();
        builder.RegisterType<MailService>().As<IMailService>().InstancePerLifetimeScope();
    }
}
