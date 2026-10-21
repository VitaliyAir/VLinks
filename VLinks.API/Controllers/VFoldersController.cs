using MediatR;
using Microsoft.AspNetCore.Mvc;
using VLinks.API.DTOs;
using VLinks.Application.Folders;
using VLinks.Domain.Abstractions;
using VLinks.Domain.Errors;

namespace VLinks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VFoldersController : ControllerBase
    {
        private readonly ISender _sender;

        public VFoldersController(ISender sender)
        {
            _sender = sender;
        }

        /// <summary>Все папки плоским списком; дерево строит UI по ParentId.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetFoldersQuery(), cancellationToken);

            return ToResponse(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFolderRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new CreateFolderCommand(request.Name, request.Icon, request.ParentId), cancellationToken);

            if (result.IsFailure)
            {
                return Failure(result.Error);
            }

            return Created("api/VFolders", new { id = result.Value });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFolderRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new UpdateFolderCommand(id, request.Name, request.Icon), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpPatch("{id:guid}/move")]
        public async Task<IActionResult> Move(Guid id, [FromBody] MoveFolderRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new MoveFolderCommand(id, request.NewParentId), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        /// <summary>Переупорядочивание папок внутри одного родителя (null — корневые папки).</summary>
        [HttpPatch("reorder")]
        public async Task<IActionResult> Reorder([FromBody] ReorderFoldersRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new ReorderFoldersCommand(request.ParentId, request.OrderedIds), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new DeleteFolderCommand(id), cancellationToken);

            return MapFailure(result) ?? NoContent();
        }

        private IActionResult ToResponse<T>(Result<T> result)
            => result.IsSuccess ? Ok(result.Value) : Failure(result.Error);

        private IActionResult? MapFailure(Result result)
            => result.IsSuccess ? null : Failure(result.Error);

        private IActionResult Failure(Error error)
        {
            if (error.Code.Contains("NotFound"))
            {
                return NotFound(error);
            }

            return error == VFolderErrors.NotEmpty || error == VFolderErrors.NameTaken
                ? Conflict(error)
                : BadRequest(error);
        }
    }
}
