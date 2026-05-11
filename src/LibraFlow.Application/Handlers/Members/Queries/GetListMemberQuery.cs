using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Members.Queries;

public class GetListMemberQuery : IRequest<PageResult<MemberResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }

    public class GetListMemberQueryHandler : IRequestHandler<GetListMemberQuery, PageResult<MemberResponse>>
    {
        private readonly IUserRepository _userRepository;

        public GetListMemberQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<PageResult<MemberResponse>> Handle(GetListMemberQuery request, CancellationToken cancellationToken)
        {
            var paged = await _userRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                u => !u.IsDeleted && (string.IsNullOrWhiteSpace(request.Search) ||
                    u.FirstName.Contains(request.Search) || u.LastName.Contains(request.Search) ||
                    u.Email.Contains(request.Search)),
                q => q.OrderBy(u => u.LastName).ThenBy(u => u.FirstName),
                cancellationToken);

            return new PageResult<MemberResponse>
            {
                Items = paged.Items.Select(u => new MemberResponse(u.Id, u.FirstName, u.LastName,
                    u.Email, u.Phone, u.MembershipDate, u.IsActive)).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }
    }
}
