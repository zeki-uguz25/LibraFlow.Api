using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Books.Commands;

public class UpdateBookCommand : IRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public int PublishYear { get; set; }
    public int TotalCopies { get; set; }
    public bool IsActive { get; set; }

    public class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
    {
        public UpdateBookCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ISBN).NotEmpty().MaximumLength(20);
            RuleFor(x => x.AuthorId).GreaterThan(0);
            RuleFor(x => x.CategoryId).GreaterThan(0);
            RuleFor(x => x.PublishYear).GreaterThan(0);
            RuleFor(x => x.TotalCopies).GreaterThan(0);
        }
    }

    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
        {
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.Id, cancellationToken);
            if (book == null)
                throw new RecordNotFoundException(AppResources.BookNotFoundMessage);

            book.Title = request.Title;
            book.ISBN = request.ISBN;
            book.AuthorId = request.AuthorId;
            book.CategoryId = request.CategoryId;
            book.PublishYear = request.PublishYear;
            book.TotalCopies = request.TotalCopies;
            book.IsActive = request.IsActive;

            _bookRepository.Update(book);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
