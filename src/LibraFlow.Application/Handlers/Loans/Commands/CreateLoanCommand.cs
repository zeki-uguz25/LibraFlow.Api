using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Loans;
using LibraFlow.Domain.Enums;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Loans.Commands;

public class CreateLoanCommand : IRequest<CreateLoanResponse>
{
    public int BookId { get; set; }
    public int UserId { get; set; }
    public DateTime DueDate { get; set; }

    public class CreateLoanCommandValidator : AbstractValidator<CreateLoanCommand>
    {
        public CreateLoanCommandValidator()
        {
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.DueDate).GreaterThan(DateTime.UtcNow);
        }
    }

    public class CreateLoanCommandHandler : IRequestHandler<CreateLoanCommand, CreateLoanResponse>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateLoanCommandHandler(
            ILoanRepository loanRepository,
            IBookRepository bookRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateLoanResponse> Handle(CreateLoanCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.BookId, cancellationToken);
            if (book == null || book.IsDeleted)
                throw new RecordNotFoundException(AppResources.BookNotFoundMessage);

            if (book.AvailableCopies <= 0)
                throw new BusinessValidationException(AppResources.BookNotAvailableMessage);

            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null || user.IsDeleted)
                throw new RecordNotFoundException(AppResources.MemberNotFoundMessage);

            book.AvailableCopies--;
            _bookRepository.Update(book);

            var loan = new Loan
            {
                BookId = request.BookId,
                UserId = request.UserId,
                LoanDate = DateTime.UtcNow,
                DueDate = request.DueDate,
                Status = LoanStatus.Active
            };

            await _loanRepository.AddAsync(loan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreateLoanResponse(loan.Id);
        }
    }
}

public record CreateLoanResponse(int Id);
