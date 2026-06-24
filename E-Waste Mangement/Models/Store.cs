namespace E_Waste_Management.Models
{
    public class Store
    {
        public int Id { get; set; }
        //public string? StoreName { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public List<Location> Locations { get; set; } = new();
    }
}
