using CarManager.DTO;
using CarManager.Entity;
using CarManager.Service;
using Microsoft.AspNetCore.Mvc;

namespace CarManager.Controllers
{
    [ApiController]
    [Route("api/cars")]
    public class CarController : ControllerBase
    {

        private CarService _carService;

        public CarController(CarService carService)
        {
            _carService = carService;
        }


        [HttpPost]
        public async Task<IActionResult> NewCar(CarCreateDTO car)
        {
            var result = await _carService.RegisterCar(car);
            if (!result.Success)
                return StatusCode(500, result);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCarById(int id)
        {
            try
            {
                var result = await _carService.GetCars(id);
                if (result == null)
                    return NotFound(new ResponseDTO { Success = false, Message = "Car not found." });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO { Success = false, Message = "An error occurred while retrieving the car.", Error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCarsByQuery([FromQuery]CarQueryParamsDTO dto)
        {
            try
            {
                var result = await _carService.GetCarsByQuery(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO { Success = false, Message = "An error occurred while retrieving the car.", Error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCar(int id, UpdateCarDTO dto)
        {
            var result = await _carService.UpdateCar(id, dto);
            if (!result.Success)
                return StatusCode(500, result);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            var result = await _carService.DeleteCar(id);
            if (!result.Success)
                return StatusCode(500, result);
            return Ok(result);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var result = await _carService.GetDashboardData();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO { Success = false, Message = "An error occurred while retrieving dashboard data.", Error = ex.Message });
            }
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var result = await _carService.GetCategories();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDTO { Success = false, Message = "An error occurred while retrieving dashboard data.", Error = ex.Message });
            }
        }
    }
}
