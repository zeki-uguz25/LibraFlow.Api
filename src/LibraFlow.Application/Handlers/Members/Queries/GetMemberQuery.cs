using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Members.Queries;

public class GetMemberQuery : IRequest<MemberResponse>
{
    public int Id { get; set; }

    public class GetMemberQueryHandler : IRequestHandler<GetMemberQuery, MemberResponse>
    {
        private readonly IUserRepository _userRepository;

        public GetMemberQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<MemberResponse> Handle(GetMemberQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);
            if (user == null || user.IsDeleted)
                throw new RecordNotFoundException(AppResources.MemberNotFoundMessage);

            return new MemberResponse(user.Id, user.FirstName, user.LastName,
                user.Email, user.Phone, user.MembershipDate, user.IsActive);
        }
    }
}

public record MemberResponse(int Id, string FirstName, string LastName,
    string Email, string? Phone, DateTime MembershipDate, bool IsActive);
