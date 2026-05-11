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

public class UserLoginCommand : IRequest<UserLoginResponse>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public class UserLoginCommandValidator : AbstractValidator<UserLoginCommand>
    {
        public UserLoginCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }

    public class UserLoginCommandHandler : IRequestHandler<UserLoginCommand, UserLoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUserLoginLogRepository _userLoginLogRepository;
        private readonly IUserGroupRepository _userGroupRepository;
        private readonly IGroupPermissionRepository _groupPermissionRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IAuthService _authService;
        private readonly IUnitOfWork _unitOfWork;

        public UserLoginCommandHandler(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IUserLoginLogRepository userLoginLogRepository,
            IUserGroupRepository userGroupRepository,
            IGroupPermissionRepository groupPermissionRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IAuthService authService,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _userLoginLogRepository = userLoginLogRepository;
            _userGroupRepository = userGroupRepository;
            _groupPermissionRepository = groupPermissionRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _authService = authService;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserLoginResponse> Handle(UserLoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

            if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
            {
                await _userLoginLogRepository.AddAsync(new UserLoginLog
                {
                    Email = request.Email,
                    IsSuccess = false,
                    FailureReason = AppResources.IncorrectLoginInformation,
                    IpAddress = _authService.GetCurrentUserIpAddress(),
                    UserAgent = _authService.GetCurrentUserUserAgent(),
                    LoginAtUtc = DateTime.UtcNow
                }, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                throw new BusinessValidationException(AppResources.IncorrectLoginInformation);
            }

            var userGroups = await _userGroupRepository.GetAllAsync(ug => ug.UserId == user.Id, cancellationToken);
            var groupIds = userGroups.Select(ug => ug.GroupId).ToList();
            var permissions = await _groupPermissionRepository.GetAllAsync(
                gp => groupIds.Contains(gp.GroupId), cancellationToken);
            var permissionCodes = permissions.Select(p => p.PermissionCode).Distinct().ToList();

            var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, permissionCodes);
            var refreshTokenValue = _tokenService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenValue,
                ExpiresAt = _tokenService.GetRefreshTokenExpiry()
            };
            await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

            await _userLoginLogRepository.AddAsync(new UserLoginLog
            {
                UserId = user.Id,
                Email = user.Email,
                IsSuccess = true,
                IpAddress = _authService.GetCurrentUserIpAddress(),
                UserAgent = _authService.GetCurrentUserUserAgent(),
                LoginAtUtc = DateTime.UtcNow
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _authService.SetUserCookies(user, accessToken, refreshTokenValue);

            return new UserLoginResponse(accessToken, refreshTokenValue);
        }
    }
}

public record UserLoginResponse(string AccessToken, string RefreshToken);
