using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class EmployeeType
    {
        public int Id { get; set; }

        [Required]
        public string? EmployeeTypeName { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}