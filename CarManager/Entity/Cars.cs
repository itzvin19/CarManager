namespace CarManager.Entity
{
    public class Cars
    {   
        public int Id { get; set; }
        public string? Brand { get; set; }

        public string? Model { get; set; }
        public string? Year { get; set; }

        public int CarTypeId { get; set; }

        public CarType CarType { get; set; }

        public int? Seats { get; set; } = 0;

        public string? Color { get; set; }

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsDeleted { get; set; }
    }
}
