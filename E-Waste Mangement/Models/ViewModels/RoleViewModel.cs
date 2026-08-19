namespace E_Waste_Management.Models.ViewModels
{
    public class RoleViewModel
    {
        public int Id { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public string DepartmentNames { get; set; } = string.Empty;

        public string LocationNames { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
    }
}