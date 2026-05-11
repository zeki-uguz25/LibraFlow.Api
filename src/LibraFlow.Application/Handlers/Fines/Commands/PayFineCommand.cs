using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.Fines.Commands;

public class PayFineCommand : IRequest
{
    public int Id { get; set; }

    public class PayFineCommandHandler : IRequestHandler<PayFineCommand>
    {
        private readonly IFineRepository _fineRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PayFineCommandHandler(IFineRepository fineRepository, IUnitOfWork unitOfWork)
        {
            _fineRepository = fineRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(PayFineCommand request, CancellationToken cancellationToken)
        {
            var fine = await _fineRepository.GetByIdAsync(request.Id, cancellationToken);
            if (fine == null)
                throw new RecordNotFoundException(AppResources.FineNotFoundMessage);

            if (fine.Status == FineStatus.Paid)
                throw new BusinessValidationException(AppResources.FineAlreadyPaidMessage);

            fine.Status = FineStatus.Paid;
            fine.PaidDate = DateTime.UtcNow;
            _fineRepository.Update(fine);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
