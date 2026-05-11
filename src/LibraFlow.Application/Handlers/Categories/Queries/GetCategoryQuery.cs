using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Categories.Queries;

public class GetCategoryQuery : IRequest<CategoryResponse>
{
    public int Id { get; set; }

    public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, CategoryResponse>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CategoryResponse> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category == null)
                throw new RecordNotFoundException(AppResources.CategoryNotFoundMessage);

            return new CategoryResponse(category.Id, category.Name, category.IsActive);
        }
    }
}

public record CategoryResponse(int Id, string Name, bool IsActive);
