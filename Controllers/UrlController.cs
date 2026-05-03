using Microsoft.AspNetCore.Mvc;
using tiny_url.Models;
using tiny_url.Repositories;

namespace tiny_url.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UrlController : ControllerBase
    {
        private readonly IUrlRepository _repo;
        public UrlController(IUrlRepository repo) => _repo = repo;

        [HttpPost("shorten")]
        public async Task<IActionResult> Shorten([FromBody] UrlRequest request)
        {
            string code = Guid.NewGuid().ToString("N").Substring(0, 6);
            var newUrl = new TinyUrl
            {
                OriginalUrl = request.Url,
                ShortCode = code,
                IsPrivate = request.IsPrivate,
                CreatedAt = DateTime.UtcNow,
                ClickCount = 0
            };
            await _repo.AddAsync(newUrl);
            var fullShortUrl = $"{Request.Scheme}://{Request.Host}/{code}";
            return Ok(new
            {
                id = newUrl.Id,
                originalUrl = newUrl.OriginalUrl,
                shortUrl = fullShortUrl, // This is the clickable link for your Angular UI
                shortCode = newUrl.ShortCode,
                isPrivate = newUrl.IsPrivate,
                clickCount = newUrl.ClickCount,
                createdAt = newUrl.CreatedAt
            });
        }

        [HttpGet("getPublicUrl")]
        public async Task<IActionResult> GetAll()
        {
            var urls = await _repo.GetAllPublicAsync();
            var response = urls.Select(u => new {
                u.Id,
                u.OriginalUrl,
                shortUrl = $"{Request.Scheme}://{Request.Host}/{u.ShortCode}",
                u.ClickCount,
                u.IsPrivate
            });

            return Ok(response);
        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> RedirectToOriginal(string code)
        {
            var urlEntry = await _repo.GetByShortenCode(code);

            if (urlEntry == null)
            {
                return NotFound("URL not found");
            }

            return Redirect(urlEntry.OriginalUrl);
        }

        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(int code)
        {
            await _repo.DeleteAsync(code);
            return NoContent();
        }

        [HttpGet("redirect/{code}")]
        public async Task<IActionResult> RedirectTo(int code)
        {
            var url = await _repo.GetByCodeAsync(code);
            if (url == null) return NotFound();

            await _repo.IncrementClickAsync(code);
            return Ok();
        }
    }
}
