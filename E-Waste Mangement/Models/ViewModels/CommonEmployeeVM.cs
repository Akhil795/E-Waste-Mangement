using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models.ViewModels
{
    public class CommonEmployeeVM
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
        public string? HODCPFNo { get; set; }

        [Required]
        public string? HODName { get; set; }

        public string? HODDesignation { get; set; }

        public string? HODDepartment { get; set; }

        [Required]
        public DateTime? JoiningDate { get; set; }
    }
}