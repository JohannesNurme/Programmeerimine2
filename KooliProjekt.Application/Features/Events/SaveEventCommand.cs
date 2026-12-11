using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Events
{
    public class SaveEventCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public string? Description { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public string? Schedule { get; set; }
        public string? Summary { get; set; }
    }

    public class SaveEventCommandHandler : IRequestHandler<SaveEventCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveEventCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult> Handle(SaveEventCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = request.Id == 0
                ? new Event()
                : await _unitOfWork.Events.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (item == null) return result.AddPropertyError(nameof(request.Id), "Event was not found.");
            if (request.Id == 0) _unitOfWork.Events.Add(item);

            item.Name = request.Name;
            item.StartTime = request.StartTime;
            item.Description = request.Description;
            item.Capacity = request.Capacity;
            item.Price = request.Price;
            item.Schedule = request.Schedule;
            item.Summary = request.Summary;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}

