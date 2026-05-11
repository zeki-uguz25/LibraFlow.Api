using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Application.Abstractions.Services;
using MediatR;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Auths.Commands;

public class UserLogoutCommand : IRequest
{
    public class UserLogoutCommandHandler : IRequestHandler<UserLogoutCommand>
    {
        private readonly IAuthService _authService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserLogoutCommandHandler(
            IAuthService authService,
            IRefreshTokenRepository refreshTokenRepository,
            IUnitOfWork unitOfWork)
        {
            _authService = authService;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UserLogoutCommand request, CancellationToken cancellationToken)
        {
            var userId = _authService.GetCurrentUserId();
            var tokens = await _refreshTokenRepository.GetAllAsync(
                rt => rt.UserId == userId && rt.RevokedAt == null, cancellationToken);

            foreach (var token in tokens)
            {
                token.RevokedAt = DateTime.UtcNow;
                _refreshTokenRepository.Update(token);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _authService.ClearUserCookies();
        }
    }
}
