namespace CarManager.DTO
{
    public class CarQueryParamsDTO
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string? Year { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public string? Color { get; set; }
        public string? Seats { get; set; }
    }
}
