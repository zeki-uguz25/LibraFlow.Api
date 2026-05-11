using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Application.Abstractions.Services;
using MediatR;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Auths.Queries;

public class GetCurrentUserQuery : IRequest<GetCurrentUserResponse>
{
    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, GetCurrentUserResponse>
    {
        private readonly IAuthService _authService;
        private readonly IUserRepository _userRepository;

        public GetCurrentUserQueryHandler(IAuthService authService, IUserRepository userRepository)
        {
            _authService = authService;
            _userRepository = userRepository;
        }

        public async Task<GetCurrentUserResponse> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            var userId = _authService.GetCurrentUserId();
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                throw new RecordNotFoundException(AppResources.UserNotFoundMessage);

            return new GetCurrentUserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.EmailConfirmed);
        }
    }
}

public record GetCurrentUserResponse(int Id, string FirstName, string LastName, string Email, bool EmailConfirmed);
