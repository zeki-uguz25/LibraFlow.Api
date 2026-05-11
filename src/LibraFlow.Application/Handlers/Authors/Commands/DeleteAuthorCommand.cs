using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Authors.Commands;

public class DeleteAuthorCommand : IRequest
{
    public int Id { get; set; }

    public class DeleteAuthorCommandHandler : IRequestHandler<DeleteAuthorCommand>
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAuthorCommandHandler(IAuthorRepository authorRepository, IUnitOfWork unitOfWork)
        {
            _authorRepository = authorRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteAuthorCommand request, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetByIdAsync(request.Id, cancellationToken);
            if (author == null)
                throw new RecordNotFoundException(AppResources.AuthorNotFoundMessage);

            _authorRepository.Delete(author);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
