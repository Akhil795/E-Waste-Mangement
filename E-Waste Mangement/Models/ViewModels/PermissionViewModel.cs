namespace E_Waste_Management.Models.ViewModels
{
    public class PermissionViewModel
    {
        public int Id { get; set; }

        public string RoleName { get; set; } = "";

        public string DepartmentNames { get; set; } = "";

        public string LocationNames { get; set; } = "";

        public string PermissionNames { get; set; } = "";

        public DateTime CreatedOn { get; set; }
    }
}