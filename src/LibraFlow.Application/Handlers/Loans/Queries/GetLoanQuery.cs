using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Loans.Queries;

public class GetLoanQuery : IRequest<LoanResponse>
{
    public int Id { get; set; }

    public class GetLoanQueryHandler : IRequestHandler<GetLoanQuery, LoanResponse>
    {
        private readonly ILoanRepository _loanRepository;

        public GetLoanQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<LoanResponse> Handle(GetLoanQuery request, CancellationToken cancellationToken)
        {
            var loan = await _loanRepository.Query()
                .Include(l => l.Book)
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

            if (loan == null)
                throw new RecordNotFoundException(AppResources.LoanNotFoundMessage);

            return new LoanResponse(loan.Id, loan.BookId, loan.Book.Title,
                loan.UserId, $"{loan.User.FirstName} {loan.User.LastName}",
                loan.LoanDate, loan.DueDate, loan.ReturnDate, loan.Status);
        }
    }
}

public record LoanResponse(int Id, int BookId, string BookTitle, int UserId, string UserName,
    DateTime LoanDate, DateTime DueDate, DateTime? ReturnDate, LoanStatus Status);
