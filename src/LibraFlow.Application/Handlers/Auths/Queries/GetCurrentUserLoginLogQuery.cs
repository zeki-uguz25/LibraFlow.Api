using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Application.Abstractions.Services;
using MediatR;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Auths.Queries;

public class GetCurrentUserLoginLogQuery : IRequest<PageResult<LoginLogResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public class GetCurrentUserLoginLogQueryHandler : IRequestHandler<GetCurrentUserLoginLogQuery, PageResult<LoginLogResponse>>
    {
        private readonly IUserLoginLogRepository _loginLogRepository;
        private readonly IAuthService _authService;

        public GetCurrentUserLoginLogQueryHandler(IUserLoginLogRepository loginLogRepository, IAuthService authService)
        {
            _loginLogRepository = loginLogRepository;
            _authService = authService;
        }

        public async Task<PageResult<LoginLogResponse>> Handle(GetCurrentUserLoginLogQuery request, CancellationToken cancellationToken)
        {
            var userId = _authService.GetCurrentUserId();
            var paged = await _loginLogRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                l => l.UserId == userId,
                q => q.OrderByDescending(l => l.LoginAtUtc),
                cancellationToken);

            return new PageResult<LoginLogResponse>
            {
                Items = paged.Items.Select(l => new LoginLogResponse(
                    l.Id, l.Email, l.IsSuccess, l.FailureReason, l.IpAddress, l.UserAgent, l.LoginAtUtc)).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }
    }
}

public record LoginLogResponse(Guid Id, string Email, bool IsSuccess, string? FailureReason,
    string? IpAddress, string? UserAgent, DateTime LoginAtUtc);
