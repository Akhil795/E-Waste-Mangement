using System.ComponentModel.DataAnnotations;
namespace E_Waste_Management.Models
{
    public class Employee
    {
        public int Id { get; set; }

        // Common

        public int EmployeeTypeId { get; set; }

        public EmployeeType? EmployeeType { get; set; }

        public string? EmploymentType { get; set; }

        public string? Name { get; set; }

        public string? Designation { get; set; }

        public string? Department { get; set; }

        public DateTime? JoiningDate { get; set; }

        public DateTime? CreatedOn { get; set; } = DateTime.Now;

        // GAIL Employee Fields

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? CPFNo { get; set; }

        public string? Grade { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public int? LocationId { get; set; }

        public Location? Location { get; set; }

        public int? SubLocationId { get; set; }

        public SubLocation? SubLocation { get; set; }

        // Common Employee Fields

        public string? HODCPFNo { get; set; }

        public string? HODName { get; set; }

        public string? HODDesignation { get; set; }

        public string? HODDepartment { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
