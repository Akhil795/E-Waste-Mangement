using System.ComponentModel.DataAnnotations;


namespace E_Waste_Management.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter department")]
        public string? DeptName { get; set; }
    }
}