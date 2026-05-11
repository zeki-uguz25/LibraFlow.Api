using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Books.Queries;

public class GetListBookQuery : IRequest<PageResult<BookResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Title { get; set; }
    public int? AuthorId { get; set; }
    public int? CategoryId { get; set; }

    public class GetListBookQueryHandler : IRequestHandler<GetListBookQuery, PageResult<BookResponse>>
    {
        private readonly IBookRepository _bookRepository;

        public GetListBookQueryHandler(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<PageResult<BookResponse>> Handle(GetListBookQuery request, CancellationToken cancellationToken)
        {
            var query = _bookRepository.Query()
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => !b.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Title))
                query = query.Where(b => b.Title.Contains(request.Title));

            if (request.AuthorId.HasValue)
                query = query.Where(b => b.AuthorId == request.AuthorId.Value);

            if (request.CategoryId.HasValue)
                query = query.Where(b => b.CategoryId == request.CategoryId.Value);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(b => b.Title)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            return new PageResult<BookResponse>
            {
                Items = items.Select(b => new BookResponse(b.Id, b.Title, b.ISBN,
                    b.AuthorId, $"{b.Author.FirstName} {b.Author.LastName}",
                    b.CategoryId, b.Category.Name,
                    b.PublishYear, b.TotalCopies, b.AvailableCopies, b.IsActive, b.CreatedDate)).ToList(),
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
