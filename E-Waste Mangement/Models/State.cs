namespace E_Waste_Management.Models
{
    public class State
    {
        public int Id { get; set; }
        //public string? StateName { get; set; }
        public string StateName { get; set; } = string.Empty;


        public List<Location> Locations { get; set; } = new();
    }
}
