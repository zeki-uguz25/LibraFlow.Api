using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Books.Queries;

public class GetBookQuery : IRequest<BookResponse>
{
    public int Id { get; set; }

    public class GetBookQueryHandler : IRequestHandler<GetBookQuery, BookResponse>
    {
        private readonly IBookRepository _bookRepository;

        public GetBookQueryHandler(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<BookResponse> Handle(GetBookQuery request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.Query()
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == request.Id && !b.IsDeleted, cancellationToken);

            if (book == null)
                throw new RecordNotFoundException(AppResources.BookNotFoundMessage);

            return new BookResponse(book.Id, book.Title, book.ISBN,
                book.AuthorId, $"{book.Author.FirstName} {book.Author.LastName}",
                book.CategoryId, book.Category.Name,
                book.PublishYear, book.TotalCopies, book.AvailableCopies, book.IsActive, book.CreatedDate);
        }
    }
}

public record BookResponse(int Id, string Title, string ISBN, int AuthorId, string AuthorName,
    int CategoryId, string CategoryName, int PublishYear, int TotalCopies, int AvailableCopies,
    bool IsActive, DateTime CreatedDate);
