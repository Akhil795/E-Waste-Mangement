using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class PermissionMaster
    {
        public int Id { get; set; }

        [Required]
        public string PermissionName { get; set; } = "";
    }
}