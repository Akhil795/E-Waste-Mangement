using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class SubLocation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select Location")]
        public int? LocationId { get; set; }

        public Location? Location { get; set; }   // Navigation

        [Required(ErrorMessage = "Sub Location is required")]
        public string? SubLocationName { get; set; }

        public string? Remarks { get; set; }
    }
}