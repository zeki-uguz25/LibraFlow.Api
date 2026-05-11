using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Application.Handlers.Auths.Emails;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Auths.Commands;

public class UserForgotPasswordCommand : IRequest
{
    public string Email { get; set; } = string.Empty;
    public string ResetUrlBase { get; set; } = string.Empty;

    public class UserForgotPasswordCommandValidator : AbstractValidator<UserForgotPasswordCommand>
    {
        public UserForgotPasswordCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }

    public class UserForgotPasswordCommandHandler : IRequestHandler<UserForgotPasswordCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public UserForgotPasswordCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async Task Handle(UserForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
                throw new RecordNotFoundException(AppResources.UserNotFoundMessage);

            user.ResetPasswordToken = Guid.NewGuid().ToString("N");
            user.ResetPasswordTokenExpiresAt = DateTime.UtcNow.AddHours(2);
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _mediator.Publish(new UserForgotPasswordNotification
            {
                Email = user.Email,
                FirstName = user.FirstName,
                Token = user.ResetPasswordToken,
                ResetUrlBase = request.ResetUrlBase
            }, cancellationToken);
        }
    }
}
