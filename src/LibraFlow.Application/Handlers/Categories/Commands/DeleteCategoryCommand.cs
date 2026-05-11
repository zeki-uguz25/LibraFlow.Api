using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Categories.Commands;

public class DeleteCategoryCommand : IRequest
{
    public int Id { get; set; }

    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category == null)
                throw new RecordNotFoundException(AppResources.CategoryNotFoundMessage);

            _categoryRepository.Delete(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
