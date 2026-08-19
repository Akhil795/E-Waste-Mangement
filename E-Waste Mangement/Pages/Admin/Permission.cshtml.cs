using E_Waste_Management.Data;
using E_Waste_Management.Models;
using E_Waste_Management.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_Waste_Management.Pages.Admin
{
    public class PermissionModel : PageModel
    {
        private readonly AppDbContext _context;

        public PermissionModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Permission Permission { get; set; } = new();

        [BindProperty]
        public List<int> SelectedPermissions { get; set; } = new();

        public List<SelectListItem> Roles { get; set; } = new();

        public List<SelectListItem> PermissionList { get; set; } = new();

        public List<PermissionViewModel> PermissionViewList { get; set; } = new();

        private void LoadDropdown()
        {
            // Role Dropdown
            Roles = _context.Roles
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.RoleName
                }).ToList();

            // Permission Dropdown
            PermissionList = _context.PermissionMasters
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.PermissionName
                }).ToList();
        }

        public void OnGet(int? id)
        {
            LoadDropdown();

            // Load Permission List
            var roles = _context.Roles.ToList();
            var permissions = _context.PermissionMasters.ToList();
            var permissionData = _context.Permissions.ToList();

            var departments = _context.Departments.ToList();
            var locations = _context.Locations.ToList();

            PermissionViewList = permissionData.Select(x =>
            {
                var role = roles.FirstOrDefault(r => r.Id == x.RoleId);

                return new PermissionViewModel
                {
                    Id = x.Id,

                    RoleName = role?.RoleName ?? "",

                    DepartmentNames = string.Join(", ",
                        departments
                        .Where(d => (role?.DepartmentIds ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Contains(d.Id.ToString()))
                        .Select(d => d.DeptName)),

                    LocationNames = string.Join(", ",
                        locations
                        .Where(l => (role?.LocationIds ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Contains(l.Id.ToString()))
                        .Select(l => l.LocationName)),

                    PermissionNames = string.Join(", ",
                        permissions
                        .Where(p => (x.PermissionIds ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Contains(p.Id.ToString()))
                        .Select(p => p.PermissionName)),

                    CreatedOn = x.CreatedOn
                };

            }).ToList();

            // Edit
            if (id != null)
            {
                Permission = _context.Permissions.FirstOrDefault(x => x.Id == id) ?? new Permission();

                if (!string.IsNullOrEmpty(Permission.PermissionIds))
                {
                    SelectedPermissions = Permission.PermissionIds
                        .Split(',')
                        .Select(int.Parse)
                        .ToList();
                }
            }
        }

        public IActionResult OnPost()
        {
            if (SelectedPermissions == null || !SelectedPermissions.Any())
            {
                ModelState.AddModelError("", "Please select at least one permission.");

                OnGet(null);

                return Page();
            }
            Console.WriteLine("OnPost Called");
            LoadDropdown();

            if (!ModelState.IsValid)
            {
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        Console.WriteLine(error.ErrorMessage);
                    }
                }

                OnGet(null);
                return Page();
            }

            Permission.PermissionIds = string.Join(",", SelectedPermissions);

            if (Permission.Id == 0)
            {
                Permission.CreatedOn = DateTime.Now;

                _context.Permissions.Add(Permission);

                TempData["Success"] = "Permission Added Successfully!";
            }
            else
            {
                var permissionInDb = _context.Permissions
                    .FirstOrDefault(x => x.Id == Permission.Id);

                if (permissionInDb != null)
                {
                    permissionInDb.RoleId = Permission.RoleId;

                    permissionInDb.PermissionIds = Permission.PermissionIds;

                    _context.Permissions.Update(permissionInDb);

                    TempData["Success"] = "Permission Updated Successfully!";
                }
            }

            _context.SaveChanges();

            return RedirectToPage();
        }

        public IActionResult OnGetDelete(int id)
        {
            var permission = _context.Permissions.Find(id);

            if (permission != null)
            {
                _context.Permissions.Remove(permission);

                _context.SaveChanges();

                TempData["Success"] = "Permission Deleted Successfully!";
            }

            return RedirectToPage();
        }
    }
}