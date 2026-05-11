using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Application.Handlers.Auths.Emails;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Auths.Commands;

public class UserVerifyEmailCommand : IRequest
{
    public string Email { get; set; } = string.Empty;
    public string VerifyUrlBase { get; set; } = string.Empty;

    public class UserVerifyEmailCommandValidator : AbstractValidator<UserVerifyEmailCommand>
    {
        public UserVerifyEmailCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }

    public class UserVerifyEmailCommandHandler : IRequestHandler<UserVerifyEmailCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public UserVerifyEmailCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async Task Handle(UserVerifyEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
                throw new RecordNotFoundException(AppResources.UserNotFoundMessage);

            user.EmailVerificationToken = Guid.NewGuid().ToString("N");
            user.EmailVerificationTokenExpiresAt = DateTime.UtcNow.AddDays(1);
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _mediator.Publish(new UserVerifyEmailNotification
            {
                Email = user.Email,
                FirstName = user.FirstName,
                Token = user.EmailVerificationToken,
                VerifyUrlBase = request.VerifyUrlBase
            }, cancellationToken);
        }
    }
}
