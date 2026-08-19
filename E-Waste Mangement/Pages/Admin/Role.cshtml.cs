using E_Waste_Management.Models.ViewModels;
using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class RoleModel : PageModel
    {
        private readonly AppDbContext _context;

        public RoleModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Role Role { get; set; } = new();

        [BindProperty]
        public List<int> SelectedDepartments { get; set; } = new();

        [BindProperty]
        public List<int> SelectedLocations { get; set; } = new();

        public List<SelectListItem> Departments { get; set; } = new();

        public List<SelectListItem> Locations { get; set; } = new();

        //public List<Role> RoleList { get; set; }
        public List<RoleViewModel> RoleList { get; set; } = new();

        public void LoadDropdown()
        {
            Departments = _context.Departments
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.DeptName
                }).ToList();

            Locations = _context.Locations
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.LocationName
                }).ToList();
        }

        //public void OnGet()
        public void OnGet(int? id = null)
        {
            LoadDropdown();

            var departments = _context.Departments.ToList();
            var locations = _context.Locations.ToList();
            var roles = _context.Roles.ToList();

            RoleList = roles.Select(r => new RoleViewModel
            {
                Id = r.Id,
                RoleName = r.RoleName,
                CreatedOn = r.CreatedOn,

                DepartmentNames = string.Join(", ",
                    departments
                        .Where(d => (r.DepartmentIds ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Contains(d.Id.ToString()))
                        .Select(d => d.DeptName)),

                LocationNames = string.Join(", ",
                    locations
                        .Where(l => (r.LocationIds ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Contains(l.Id.ToString()))
                        .Select(l => l.LocationName))
            }).ToList();

            if (id != null)
            {
                Role = _context.Roles.FirstOrDefault(x => x.Id == id);

                if (Role != null)
                {
                    if (!string.IsNullOrEmpty(Role.DepartmentIds))
                    {
                        SelectedDepartments = Role.DepartmentIds
                            .Split(',')
                            .Select(int.Parse)
                            .ToList();
                    }

                    if (!string.IsNullOrEmpty(Role.LocationIds))
                    {
                        SelectedLocations = Role.LocationIds
                            .Split(',')
                            .Select(int.Parse)
                            .ToList();
                    }
                }
            }
        }
       
        public IActionResult OnPost()
        {
            LoadDropdown();

            if (!ModelState.IsValid)
            {
                OnGet();
                return Page();
            }

            // ADD
            if (Role.Id == 0)
            {
                Role.DepartmentIds = string.Join(",", SelectedDepartments);
                Role.LocationIds = string.Join(",", SelectedLocations);
                Role.CreatedOn = DateTime.Now;

                _context.Roles.Add(Role);

                TempData["Success"] = "Role Added Successfully!";
            }
            // UPDATE
            else
            {
                var roleInDb = _context.Roles.FirstOrDefault(x => x.Id == Role.Id);

                if (roleInDb != null)
                {
                    roleInDb.RoleName = Role.RoleName;
                    roleInDb.DepartmentIds = string.Join(",", SelectedDepartments);
                    roleInDb.LocationIds = string.Join(",", SelectedLocations);

                    _context.Roles.Update(roleInDb);

                    TempData["Success"] = "Role Updated Successfully!";
                }
            }

            _context.SaveChanges();

            return RedirectToPage();
        }

        public IActionResult OnGetDelete(int id)
        {
            var role = _context.Roles.Find(id);

            if (role != null)
            {
                _context.Roles.Remove(role);

                _context.SaveChanges();
            }

            TempData["Success"] = "Role Deleted Successfully!";

            return RedirectToPage();
        }
    }
}