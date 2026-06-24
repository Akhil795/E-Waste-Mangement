using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Location Name is required")]
        public string? LocationName { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string? LocationAddress { get; set; }

        [Required(ErrorMessage = "Please select State")]
        public int? StateId { get; set; }
        public State? State { get; set; }

        [Required(ErrorMessage = "Please select Store")]
        public int? StoreId { get; set; }
        public Store? Store { get; set; }
        public string? GSTNo { get; set; }

        [Required(ErrorMessage = "Plant Code is required")]
        public string? PlantCode { get; set; }

        public string? GLCode { get; set; }

        public string? ContactPerson { get; set; }

        public string? Remarks { get; set; }
    }
}