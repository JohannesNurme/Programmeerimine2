using System.Collections.Generic;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.EventFiles
{
    public class ListFilesQuery : IRequest<OperationResult<List<EventFileDto>>>
    {
        public int EventId { get; set; }
    }
}