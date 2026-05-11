using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Categories.Queries;

public class GetListCategoryQuery : IRequest<PageResult<CategoryResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public class GetListCategoryQueryHandler : IRequestHandler<GetListCategoryQuery, PageResult<CategoryResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetListCategoryQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<PageResult<CategoryResponse>> Handle(GetListCategoryQuery request, CancellationToken cancellationToken)
        {
            var paged = await _categoryRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                null,
                q => q.OrderBy(c => c.Name),
                cancellationToken);

            return new PageResult<CategoryResponse>
            {
                Items = paged.Items.Select(c => new CategoryResponse(c.Id, c.Name, c.IsActive)).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }
    }
}
