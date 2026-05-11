using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using OpenCrafter.Core.Security;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Auths.Commands;

public class UserResetPasswordCommand : IRequest
{
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;

    public class UserResetPasswordCommandValidator : AbstractValidator<UserResetPasswordCommand>
    {
        public UserResetPasswordCommandValidator()
        {
            RuleFor(x => x.Token).NotEmpty();
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6);
        }
    }

    public class UserResetPasswordCommandHandler : IRequestHandler<UserResetPasswordCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public UserResetPasswordCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UserResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetAsync(
                u => u.ResetPasswordToken == request.Token && u.ResetPasswordTokenExpiresAt > DateTime.UtcNow,
                cancellationToken);

            if (user == null)
                throw new BusinessValidationException("Invalid or expired reset token.");

            var (hash, salt) = _passwordHasher.HashPassword(request.NewPassword);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
            user.ResetPasswordToken = null;
            user.ResetPasswordTokenExpiresAt = null;

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
