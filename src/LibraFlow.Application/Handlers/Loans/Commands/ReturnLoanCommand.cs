using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Fines;
using LibraFlow.Domain.Enums;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Loans.Commands;

public class ReturnLoanCommand : IRequest
{
    public int Id { get; set; }

    public class ReturnLoanCommandHandler : IRequestHandler<ReturnLoanCommand>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IFineRepository _fineRepository;
        private readonly IUnitOfWork _unitOfWork;

        // Fine per day for overdue loans (in TL)
        private const decimal DailyFineAmount = 1.0m;

        public ReturnLoanCommandHandler(
            ILoanRepository loanRepository,
            IBookRepository bookRepository,
            IFineRepository fineRepository,
            IUnitOfWork unitOfWork)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
            _fineRepository = fineRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ReturnLoanCommand request, CancellationToken cancellationToken)
        {
            var loan = await _loanRepository.GetByIdAsync(request.Id, cancellationToken);
            if (loan == null)
                throw new RecordNotFoundException(AppResources.LoanNotFoundMessage);

            if (loan.Status == LoanStatus.Returned)
                throw new BusinessValidationException(AppResources.LoanAlreadyReturnedMessage);

            var returnDate = DateTime.UtcNow;
            loan.ReturnDate = returnDate;
            loan.Status = LoanStatus.Returned;
            _loanRepository.Update(loan);

            var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken);
            if (book != null)
            {
                book.AvailableCopies++;
                _bookRepository.Update(book);
            }

            if (returnDate > loan.DueDate)
            {
                var overdueDays = (int)(returnDate - loan.DueDate).TotalDays;
                var fineAmount = overdueDays * DailyFineAmount;
                await _fineRepository.AddAsync(new Fine
                {
                    LoanId = loan.Id,
                    UserId = loan.UserId,
                    Amount = fineAmount,
                    Status = FineStatus.Pending,
                    CreatedDate = returnDate
                }, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
