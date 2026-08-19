using System.ComponentModel.DataAnnotations;
namespace E_Waste_Management.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        public string RoleName { get; set; } = string.Empty;

        public string DepartmentIds { get; set; } = string.Empty;

        public string LocationIds { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
