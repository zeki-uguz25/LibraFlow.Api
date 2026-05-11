using LibraFlow.Application.Abstractions.Repositories;
using MediatR;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Authors.Queries;

public class GetAuthorQuery : IRequest<AuthorResponse>
{
    public int Id { get; set; }

    public class GetAuthorQueryHandler : IRequestHandler<GetAuthorQuery, AuthorResponse>
    {
        private readonly IAuthorRepository _authorRepository;

        public GetAuthorQueryHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<AuthorResponse> Handle(GetAuthorQuery request, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetByIdAsync(request.Id, cancellationToken);
            if (author == null)
                throw new RecordNotFoundException(AppResources.AuthorNotFoundMessage);

            return new AuthorResponse(author.Id, author.FirstName, author.LastName, author.Bio, author.IsActive);
        }
    }
}

public record AuthorResponse(int Id, string FirstName, string LastName, string? Bio, bool IsActive);
