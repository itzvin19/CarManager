using CarManager.Data;
using CarManager.DTO;
using CarManager.Entity;
using Microsoft.EntityFrameworkCore;

namespace CarManager.Service
{
    public class CarService
    {
        private readonly AppDbContext _context;

        public CarService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<ResponseDTO> RegisterCar(CarCreateDTO car)
        {
            try
            {
                string? imagePath = null;

                var newCar = new Cars
                {
                    Brand = car.Brand,
                    Year = car.Year,
                    CarTypeId = car.CarTypeId,
                    Seats = car.Seats,
                    Model = car.Model,
                    Color = car.Color,
                    Price = car.Price,
                };

                if (car.Image != null)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(car.Image.FileName);
                    var fullPath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await car.Image.CopyToAsync(stream);
                    }

                    imagePath = $"/uploads/{fileName}";
                    newCar.ImageUrl = imagePath;
                }


                await _context.Cars.AddAsync(newCar);
                await _context.SaveChangesAsync();

                return new ResponseDTO
                {
                    Success = true,
                    Message = "Car registered successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseDTO
                {
                    Message = "An error occurred while registering the car.",
                    Error = ex.Message
                };
            }
        }

        public async Task<List<Cars>> GetCars()
        {
            return await _context.Cars
                .Where(x => !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<PagedResult<Cars>> GetCarsByQuery(CarQueryParamsDTO dto)
        {
            var query = _context.Cars.Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(dto.Brand))
            {
                query = query.Where(x => x.Brand.Contains(dto.Brand));
            }

            if (!string.IsNullOrWhiteSpace(dto.Model))
            {
                query = query.Where(x => x.Model.Contains(dto.Model));
            }

            if (!string.IsNullOrWhiteSpace(dto.Color))
            {
                query = query.Where(x => x.Color.Contains(dto.Color));
            }

            if (!string.IsNullOrWhiteSpace(dto.Year))
            {
                query = query.Where(x => x.Year.Contains(dto.Year));
            }

            if (!string.IsNullOrWhiteSpace(dto.Seats))
            {
                if (int.TryParse(dto.Seats, out int seats))
                {
                    query = query.Where(x => x.Seats == seats);
                }
            }

            var total = await query.CountAsync();
            var items = await query
                         .Skip((dto.Page - 1) * dto.PageSize)
                         .Take(dto.PageSize)
                         .ToListAsync();

            return new PagedResult<Cars>
            {
                Items = items,
                Total = total,
                Page = dto.Page,
                PageSize = dto.PageSize
            };
        }


        public async Task<List<Cars>> GetCars(int id)
        {
            return await _context.Cars
                .Where(x => !x.IsDeleted && x.Id == id)
                .ToListAsync();
        }


        public async Task<ResponseDTO> UpdateCar(int id, UpdateCarDTO dto)
        {

            var car = await _context.Cars.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (car == null)
            {
                return new ResponseDTO
                {
                    Success = false,
                    Error = "Car not found."
                };
            }


            car.Brand = dto.Brand;
            car.Year = dto.Year;
            car.Seats = dto.Seats;
            car.Model = dto.Model;
            car.Color = dto.Color;
            car.CarTypeId = dto.CarTypeId;
            car.Price = dto.Price;

            if (dto.Image != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                var fullPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }
                car.ImageUrl = $"/uploads/{fileName}"; ;
            }

            await _context.SaveChangesAsync();

            return new ResponseDTO
            {
                Success = true,
                Message = "Car updated successfully."
            };
        }

        public async Task<ResponseDTO> DeleteCar(int id)
        {
            var car = await _context.Cars.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (car == null)
            {
                return new ResponseDTO
                {
                    Success = false,
                    Error = "Car not found."
                };
            }
            car.IsDeleted = true;
            await _context.SaveChangesAsync();
            return new ResponseDTO
            {
                Success = true,
                Message = "Car deleted successfully."
            };
        }

        public async Task<DashboardDTO> GetDashboardData()
        {
            var totalCars = await _context.Cars.CountAsync(x => !x.IsDeleted);
            var totalAssetsPrice = await _context.Cars.Where(x => !x.IsDeleted).SumAsync(x => x.Price);

            return new DashboardDTO
            {
                TotalCars = totalCars,
                TotalAssetsPrice = totalAssetsPrice
            };
        }

        public async Task<List<CarType>> GetCategories()
        {
            var categories = await _context.CarTypes.ToListAsync();
            return categories;
        }
    }
}
