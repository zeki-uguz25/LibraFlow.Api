using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Fines.Queries;

public class GetFineQuery : IRequest<FineResponse>
{
    public int Id { get; set; }

    public class GetFineQueryHandler : IRequestHandler<GetFineQuery, FineResponse>
    {
        private readonly IFineRepository _fineRepository;

        public GetFineQueryHandler(IFineRepository fineRepository)
        {
            _fineRepository = fineRepository;
        }

        public async Task<FineResponse> Handle(GetFineQuery request, CancellationToken cancellationToken)
        {
            var fine = await _fineRepository.Query()
                .Include(f => f.Loan).ThenInclude(l => l.Book)
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);

            if (fine == null)
                throw new RecordNotFoundException(AppResources.FineNotFoundMessage);

            return new FineResponse(fine.Id, fine.LoanId, fine.UserId,
                $"{fine.User.FirstName} {fine.User.LastName}",
                fine.Loan.Book.Title, fine.Amount, fine.Status, fine.PaidDate, fine.CreatedDate);
        }
    }
}

public record FineResponse(int Id, int LoanId, int UserId, string UserName,
    string BookTitle, decimal Amount, FineStatus Status, DateTime? PaidDate, DateTime CreatedDate);
