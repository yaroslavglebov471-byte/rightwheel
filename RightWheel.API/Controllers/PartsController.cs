using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RightWheel.Application.DTO.Request;
using RightWheel.Application.Services;

namespace RightWheel.API.Controllers
{
    [ApiController]
    [Route("api/parts")]
    public class PartsController : ControllerBase
    {
        private readonly IPartService _partService;

        public PartsController(IPartService partService) => _partService = partService;

        [HttpGet]
        public async Task<IActionResult> GetAllParts([FromQuery] PartsQuery partsQuery)
        {
            var (items, total) = await _partService.GetAllPartsAsync(partsQuery);
            return Ok(new { items, total });
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            var part = await _partService.GetPartByIdAsync(id, ct);
            return Ok(part);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> EditById(long id, PartRequest request) 
        {
            await _partService.EditByIdAsync(id, request);
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePart(PartRequest request)
        {
            long id = await _partService.CreatePartAsync(request);
            return Ok(new {id});
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteById(long id)
        {
            await _partService.DeleteByIdAsync(id);
            return NoContent();
        }

        [HttpPost("{id:long}/quantity")]
        public async Task<IActionResult> ChangeQuantity(long id, [FromQuery, BindRequired] int amount, CancellationToken ct)
        {
            var quantity = await _partService.ChangeQuantityAsync(id, amount, ct);
            return Ok(new { quantity });
        } 
    }
}
