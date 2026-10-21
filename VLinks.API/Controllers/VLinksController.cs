using MediatR;
using Microsoft.AspNetCore.Mvc;
using VLinks.API.DTOs;
using VLinks.Application.Clicks;
using VLinks.Application.Links;
using VLinks.Domain.Abstractions;

namespace VLinks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VLinksController : ControllerBase
    {
        private readonly ISender _sender;

        public VLinksController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] Guid? folderId,
            [FromQuery] string? tag,
            [FromQuery] string? domain,
            [FromQuery] string? search,
            [FromQuery] bool? isFavorite,
            [FromQuery] bool withoutFolder = false,
            [FromQuery] bool isArchived = false,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(
                new GetLinksQuery(folderId, tag, domain, search, isFavorite, withoutFolder, isArchived, page, pageSize),
                cancellationToken);

            return ToResponse(result);
        }

        /// <summary>Теги владельца с числом ссылок — для фильтра в UI.</summary>
        [HttpGet("tags")]
        public async Task<IActionResult> GetTags(CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetTagsQuery(), cancellationToken);

            return ToResponse(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetLinkByIdQuery(id), cancellationToken);

            return ToResponse(result);
        }

        /// <summary>
        /// Сохранить ссылку (вставка адреса или расширение браузера). Если такой адрес уже есть — 200 и существующая
        /// ссылка (присланные поля обновляются), иначе 201.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveLinkRequest request, CancellationToken cancellationToken)
        {
            var command = new SaveLinkCommand(
                request.Url,
                request.Title,
                request.Description,
                request.FaviconUrl,
                request.PreviewImageUrl,
                request.SelectedText,
                request.Tags,
                request.FolderId,
                request.Source,
                request.CreateShortLink);

            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return Failure(result.Error);
            }

            return result.Value.IsNew
                ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
                : Ok(result.Value);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLinkRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new UpdateLinkCommand(id, request.Title, request.Description, request.Tags), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpPatch("{id:guid}/favorite")]
        public async Task<IActionResult> SetFavorite(Guid id, [FromBody] SetFlagRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new SetLinkFavoriteCommand(id, request.Value), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpPatch("{id:guid}/archive")]
        public async Task<IActionResult> SetArchived(Guid id, [FromBody] SetFlagRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new SetLinkArchivedCommand(id, request.Value), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpPatch("{id:guid}/move")]
        public async Task<IActionResult> Move(Guid id, [FromBody] MoveLinkRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new MoveLinkCommand(id, request.FolderId), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new DeleteLinkCommand(id), cancellationToken);

            return MapFailure(result) ?? NoContent();
        }

        [HttpPost("{id:guid}/refresh-metadata")]
        public async Task<IActionResult> RefreshMetadata(Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new RefreshLinkMetadataCommand(id), cancellationToken);

            return MapFailure(result) ?? Accepted();
        }

        /// <summary>Владелец открыл ссылку из приложения/расширения (UI вызывает через fetch с keepalive).</summary>
        [HttpPost("{id:guid}/clicks")]
        public async Task<IActionResult> RecordOpen(Guid id, [FromBody] RecordOpenRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new RecordLinkOpenCommand(id, request.Source, Request.Headers.UserAgent.ToString()),
                cancellationToken);

            return MapFailure(result) ?? Accepted();
        }

        [HttpGet("{id:guid}/clicks")]
        public async Task<IActionResult> GetClicks(
            Guid id,
            [FromQuery] bool includeBots = false,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetLinkClicksQuery(id, includeBots, page, pageSize), cancellationToken);

            return ToResponse(result);
        }

        private IActionResult ToResponse<T>(Result<T> result)
            => result.IsSuccess ? Ok(result.Value) : Failure(result.Error);

        private IActionResult? MapFailure(Result result)
            => result.IsSuccess ? null : Failure(result.Error);

        private IActionResult Failure(Error error)
            => error.Code.Contains("NotFound") ? NotFound(error) : BadRequest(error);
    }
}
