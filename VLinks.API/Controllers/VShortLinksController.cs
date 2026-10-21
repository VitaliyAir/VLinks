using MediatR;
using Microsoft.AspNetCore.Mvc;
using VLinks.API.DTOs;
using VLinks.Application.ShortLinks;
using VLinks.Domain.Abstractions;

namespace VLinks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VShortLinksController : ControllerBase
    {
        private readonly ISender _sender;

        public VShortLinksController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateShortLinkRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new CreateShortLinkCommand(request.LinkId, request.ExpiresAt), cancellationToken);

            if (result.IsFailure)
            {
                return Failure(result.Error);
            }

            return Created(result.Value.ShortUrl, result.Value);
        }

        [HttpPatch("{id:guid}/active")]
        public async Task<IActionResult> SetActive(Guid id, [FromBody] SetFlagRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new SetShortLinkActiveCommand(id, request.Value), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpPatch("{id:guid}/expiry")]
        public async Task<IActionResult> SetExpiry(Guid id, [FromBody] SetShortLinkExpiryRequest request, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new SetShortLinkExpiryCommand(id, request.ExpiresAt), cancellationToken);

            return MapFailure(result) ?? Ok();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new DeleteShortLinkCommand(id), cancellationToken);

            return MapFailure(result) ?? NoContent();
        }

        private IActionResult? MapFailure(Result result)
            => result.IsSuccess ? null : Failure(result.Error);

        private IActionResult Failure(Error error)
            => error.Code.Contains("NotFound") ? NotFound(error) : BadRequest(error);
    }
}
