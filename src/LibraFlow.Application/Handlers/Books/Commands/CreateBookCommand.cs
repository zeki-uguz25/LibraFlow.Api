using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Books;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Books.Commands;

public class CreateBookCommand : IRequest<CreateBookResponse>
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public int PublishYear { get; set; }
    public int TotalCopies { get; set; }

    public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
    {
        public CreateBookCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ISBN).NotEmpty().MaximumLength(20);
            RuleFor(x => x.AuthorId).GreaterThan(0);
            RuleFor(x => x.CategoryId).GreaterThan(0);
            RuleFor(x => x.PublishYear).GreaterThan(0);
            RuleFor(x => x.TotalCopies).GreaterThan(0);
        }
    }

    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, CreateBookResponse>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateBookCommandHandler(
            IBookRepository bookRepository,
            IAuthorRepository authorRepository,
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateBookResponse> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetByIdAsync(request.AuthorId, cancellationToken);
            if (author == null)
                throw new RecordNotFoundException(AppResources.AuthorNotFoundMessage);

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
            if (category == null)
                throw new RecordNotFoundException(AppResources.CategoryNotFoundMessage);

            var book = new Book
            {
                Title = request.Title,
                ISBN = request.ISBN,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId,
                PublishYear = request.PublishYear,
                TotalCopies = request.TotalCopies,
                AvailableCopies = request.TotalCopies,
                CreatedDate = DateTime.UtcNow
            };

            await _bookRepository.AddAsync(book, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreateBookResponse(book.Id);
        }
    }
}

public record CreateBookResponse(int Id);
