using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Application.Abstractions.Services;
using LibraFlow.Domain.Entities.Auths;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using OpenCrafter.Core.Security;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Auths.Commands;

public class GenerateRefreshTokenCommand : IRequest<GenerateRefreshTokenResponse>
{
    public string RefreshToken { get; set; } = string.Empty;

    public class GenerateRefreshTokenCommandValidator : AbstractValidator<GenerateRefreshTokenCommand>
    {
        public GenerateRefreshTokenCommandValidator()
        {
            RuleFor(x => x.RefreshToken).NotEmpty();
        }
    }

    public class GenerateRefreshTokenCommandHandler : IRequestHandler<GenerateRefreshTokenCommand, GenerateRefreshTokenResponse>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserGroupRepository _userGroupRepository;
        private readonly IGroupPermissionRepository _groupPermissionRepository;
        private readonly ITokenService _tokenService;
        private readonly IAuthService _authService;
        private readonly IUnitOfWork _unitOfWork;

        public GenerateRefreshTokenCommandHandler(
            IRefreshTokenRepository refreshTokenRepository,
            IUserRepository userRepository,
            IUserGroupRepository userGroupRepository,
            IGroupPermissionRepository groupPermissionRepository,
            ITokenService tokenService,
            IAuthService authService,
            IUnitOfWork unitOfWork)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _userRepository = userRepository;
            _userGroupRepository = userGroupRepository;
            _groupPermissionRepository = groupPermissionRepository;
            _tokenService = tokenService;
            _authService = authService;
            _unitOfWork = unitOfWork;
        }

        public async Task<GenerateRefreshTokenResponse> Handle(GenerateRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var existingToken = await _refreshTokenRepository.GetActiveTokenAsync(request.RefreshToken, cancellationToken);
            if (existingToken == null)
                throw new UnauthorizedException("Invalid or expired refresh token.");

            var user = await _userRepository.GetByIdAsync(existingToken.UserId, cancellationToken);
            if (user == null)
                throw new RecordNotFoundException(AppResources.UserNotFoundMessage);

            existingToken.RevokedAt = DateTime.UtcNow;
            _refreshTokenRepository.Update(existingToken);

            var userGroups = await _userGroupRepository.GetAllAsync(ug => ug.UserId == user.Id, cancellationToken);
            var groupIds = userGroups.Select(ug => ug.GroupId).ToList();
            var permissions = await _groupPermissionRepository.GetAllAsync(gp => groupIds.Contains(gp.GroupId), cancellationToken);
            var permissionCodes = permissions.Select(p => p.PermissionCode).Distinct().ToList();

            var newAccessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, permissionCodes);
            var newRefreshTokenValue = _tokenService.GenerateRefreshToken();

            var newRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshTokenValue,
                ExpiresAt = _tokenService.GetRefreshTokenExpiry()
            };
            await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _authService.SetUserCookies(user, newAccessToken, newRefreshTokenValue);

            return new GenerateRefreshTokenResponse(newAccessToken, newRefreshTokenValue);
        }
    }
}

public record GenerateRefreshTokenResponse(string AccessToken, string RefreshToken);
