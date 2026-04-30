using CarManager.Entity;
using System.ComponentModel.DataAnnotations;

namespace CarManager.DTO
{
    public class UpdateCarDTO
    {
        [Required(ErrorMessage = "La marca es obligatoria")]
        public string Brand { get; set; }

        [Required(ErrorMessage = "El año es obligatorio")]
        public string Year { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El tipo de auto es inválido")]
        public int CarTypeId { get; set; }

        [Required(ErrorMessage = "El modelo es obligatorio")]
        public string Model { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Los asientos deben ser mayor a 0")]
        public int Seats { get; set; }

        [Required(ErrorMessage = "El color es obligatorio")]
        public string Color { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Price { get; set; }

        public IFormFile? Image { get; set; }
    }
}
