using Microsoft.AspNetCore.Mvc;
using RightWheel.API.Requests;
using RightWheel.Application.Services;

namespace RightWheel.API.Controllers
{
    [ApiController]
    [Route("/parts")]
    public class ImagesController : ControllerBase
    {
        private readonly IImageService _imageService;

        public ImagesController(IImageService imageService) => _imageService = imageService;

        [HttpPost("{partId:long}/images")]
        public async Task<IActionResult> UploadImage([FromForm] UploadImageRequest request, long partId, CancellationToken ct)
        {
            await using var stream = request.File.OpenReadStream();
            var (id, url) = await _imageService.UploadImageAsync(partId, stream, request.File.ContentType, request.File.Length, ct);
            return StatusCode(StatusCodes.Status201Created, new {id, url});
        }

        [HttpDelete("{partId:long}/images/{imageId:long}")]
        public async Task<IActionResult> DeleteImage(long imageId, long partId, CancellationToken ct)
        {
            await _imageService.DeleteImageAsync(imageId, partId, ct);
            return NoContent();
        }
    }
}
