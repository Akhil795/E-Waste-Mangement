using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class Permission
    {
        public int Id { get; set; }

        [Required]
        public int RoleId { get; set; }

        public Role? Role { get; set; }

        //[Required]
        public string PermissionIds { get; set; } = "";

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}