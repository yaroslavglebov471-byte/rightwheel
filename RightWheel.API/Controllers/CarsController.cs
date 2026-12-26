using Microsoft.AspNetCore.Mvc;
using RightWheel.Application.Services;

namespace RightWheel.API.Controllers
{
    [ApiController]
    [Route("api/cars")]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarsController(ICarService carService) => _carService = carService;

        [HttpGet]
        public async Task<IActionResult> GetAllCarsConfiguration()
        {
            var cars = await _carService.GetAllCarsConfigurationAsync();
            return Ok(cars);
        }
    }
}
