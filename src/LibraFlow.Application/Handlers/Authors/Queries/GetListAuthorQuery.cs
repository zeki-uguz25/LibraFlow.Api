using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Authors.Queries;

public class GetListAuthorQuery : IRequest<PageResult<AuthorResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }

    public class GetListAuthorQueryHandler : IRequestHandler<GetListAuthorQuery, PageResult<AuthorResponse>>
    {
        private readonly IAuthorRepository _authorRepository;

        public GetListAuthorQueryHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<PageResult<AuthorResponse>> Handle(GetListAuthorQuery request, CancellationToken cancellationToken)
        {
            var paged = await _authorRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                a => (string.IsNullOrWhiteSpace(request.Search) ||
                    a.FirstName.Contains(request.Search) || a.LastName.Contains(request.Search)),
                q => q.OrderBy(a => a.LastName).ThenBy(a => a.FirstName),
                cancellationToken);

            return new PageResult<AuthorResponse>
            {
                Items = paged.Items.Select(a => new AuthorResponse(a.Id, a.FirstName, a.LastName, a.Bio, a.IsActive)).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }
    }
}
