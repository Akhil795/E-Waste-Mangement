using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class Store
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select State")]
        public int? StateId { get; set; }

        public State? State { get; set; }

        [Required(ErrorMessage = "Store Name is required")]
        public string StoreName { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public List<Location> Locations { get; set; } = new();
    }
}