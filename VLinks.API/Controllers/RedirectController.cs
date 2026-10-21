using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VLinks.Application.ShortLinks;

namespace VLinks.API.Controllers
{
    /// <summary>Публичный переход по короткой ссылке: 302 на исходный адрес, клик записывается в фоне.</summary>
    [AllowAnonymous]
    [ApiController]
    public class RedirectController : ControllerBase
    {
        private readonly ISender _sender;

        public RedirectController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> Follow(string code, CancellationToken cancellationToken)
        {
            var command = new FollowShortLinkCommand(
                code,
                HttpContext.Connection.RemoteIpAddress,
                Request.Headers.UserAgent.ToString(),
                Request.Headers.Referer.ToString());

            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return NotFound();
            }

            // Без кеша браузера: каждый переход доходит до сервера и считается.
            Response.Headers.CacheControl = "no-store";
            return Redirect(result.Value);
        }
    }
}
