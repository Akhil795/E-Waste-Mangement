using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models.ViewModels
{
    public class GailEmployeeVM
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeTypeId { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Designation { get; set; }

        [Required]
        public string? Department { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10,12}$")]
        public string? Mobile { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{8}$")]
        public string? CPFNo { get; set; }

        [Required]
        public string? Grade { get; set; }

        public DateTime? DateOfBirth { get; set; }


        [Required(ErrorMessage = "Joining Date is required")]
        public DateTime? JoiningDate { get; set; }
        //public DateTime? JoiningDate { get; set; }

        [Required]
        public int? LocationId { get; set; }

        [Required]
        public int? SubLocationId { get; set; }
    }
}