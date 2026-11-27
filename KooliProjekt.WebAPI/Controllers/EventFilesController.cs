using System.IO;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.EventFiles;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    [Route("api/events/{eventId:int}/files")]
    public class EventFilesController : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public EventFilesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> AddFile(int eventId, IFormFile file)
        {
            if (file == null)
            {
                return BadRequest("A file is required.");
            }

            using var inputStream = file.OpenReadStream();
            var result = await _mediator.Send(new AddFileCommand
            {
                EventId = eventId,
                FileName = Path.GetFileName(file.FileName),
                FileSize = file.Length,
                InputStream = inputStream
            });
            return Result(result);
        }

        [HttpGet]
        public async Task<IActionResult> ListFiles(int eventId, [FromQuery] ListFilesQuery query)
        {
            query.EventId = eventId;
            return Result(await _mediator.Send(query));
        }

        [HttpGet("{fileId:int}")]
        public async Task<IActionResult> GetFile(int eventId, int fileId)
        {
            var result = await _mediator.Send(new GetFileCommand { EventId = eventId, FileId = fileId });
            if (result.HasErrors)
            {
                return BadRequest(result);
            }

            if (result.Value == null)
            {
                return NotFound();
            }

            return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
        }

        [HttpDelete("{fileId:int}")]
        public async Task<IActionResult> DeleteFile(int eventId, int fileId)
        {
            return Result(await _mediator.Send(new DeleteFileCommand { EventId = eventId, FileId = fileId }));
        }

    }
}
