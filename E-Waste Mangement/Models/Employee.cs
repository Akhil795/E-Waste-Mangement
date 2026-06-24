using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Only characters allowed")]
        public string? Name { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Only characters allowed")]
        public string? Designation { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Only characters allowed")]
        public string? Department { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Enter valid email")]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10,12}$", ErrorMessage = "Mobile must be 10–12 digits")]
        public string? Mobile { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{8}$", ErrorMessage = "CPF must be exactly 8 digits")]
        public string? CPFNo { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Only letters & numbers allowed")]
        public string? Grade { get; set; }

        // OPTIONAL FIELDS
        public DateTime? DateOfBirth { get; set; }
        public DateTime? JoiningDate { get; set; }

        
        //[Required(ErrorMessage = "Please select Location")]
       
        //public Location? Location { get; set; }

        //[Required(ErrorMessage = "Please select Sub Location")]
        
        //public SubLocation? SubLocation { get; set; }
        

        //public int? LocationId { get; set; }
        //public int? SubLocationId { get; set; }

        public string? EmploymentType { get; set; }
        [Required(ErrorMessage = "Please select Location")]
        public int? LocationId { get; set; }

        [Required(ErrorMessage = "Please select Sub Location")]
        public int? SubLocationId { get; set; }

        public Location? Location { get; set; }

        public SubLocation? SubLocation { get; set; }

        public int? EmployeeTypeId { get; set; }

        public EmployeeType? EmployeeType { get; set; }
    }
}