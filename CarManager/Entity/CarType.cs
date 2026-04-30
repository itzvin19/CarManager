namespace CarManager.Entity
{
    public class CarType
    {
        public int Id { get; set; }
        public string Type { get; set; }

        public ICollection<Cars> Cars { get; set; }
    }
}
