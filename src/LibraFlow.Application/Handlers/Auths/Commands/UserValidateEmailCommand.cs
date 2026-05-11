using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Auths.Commands;

public class UserValidateEmailCommand : IRequest
{
    public string Token { get; set; } = string.Empty;

    public class UserValidateEmailCommandValidator : AbstractValidator<UserValidateEmailCommand>
    {
        public UserValidateEmailCommandValidator()
        {
            RuleFor(x => x.Token).NotEmpty();
        }
    }

    public class UserValidateEmailCommandHandler : IRequestHandler<UserValidateEmailCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserValidateEmailCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UserValidateEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetAsync(
                u => u.EmailVerificationToken == request.Token && u.EmailVerificationTokenExpiresAt > DateTime.UtcNow,
                cancellationToken);

            if (user == null)
                throw new BusinessValidationException("Invalid or expired verification token.");

            user.EmailConfirmed = true;
            user.EmailVerificationToken = null;
            user.EmailVerificationTokenExpiresAt = null;

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
