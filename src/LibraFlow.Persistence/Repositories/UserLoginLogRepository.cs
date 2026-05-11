using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Auths;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class UserLoginLogRepository : EFEntityBaseRepository<UserLoginLog, LibraFlowDbContext>, IUserLoginLogRepository
{
    public UserLoginLogRepository(LibraFlowDbContext context) : base(context) { }
}
