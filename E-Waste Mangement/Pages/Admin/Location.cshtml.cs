using E_Waste_Management.Data;
using E_Waste_Management.Models;
using E_Waste_Management.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class LocationModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly ExcelServices _excelService;

        public LocationModel(AppDbContext context, ExcelServices excelService)
        {
            _context = context;
            _excelService = excelService;
        }

        [BindProperty]
        public Location Location { get; set; }
        public List<Location> LocationList { get; set; } = new();

        public List<SelectListItem> States { get; set; }
        public List<SelectListItem> Stores { get; set; }

        public void OnGet()
        {
            LoadDropdowns();
            LocationList = _context.Locations
            .Include(x => x.State)
            .Include(x => x.Store)
            .ToList();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return Page();
            }

            _context.Locations.Add(Location);
            _context.SaveChanges();

            TempData["Success"] = "Location Added Successfully!";
            return RedirectToPage();
        }

        public void LoadDropdowns()
        {
            
            States = _context.States
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.StateName
                }).ToList();

            Stores = _context.Stores
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.StoreName
                }).ToList();
        }
       
        public IActionResult OnGetExportExcel()
        {
            var locations = _context.Locations
                .Include(x => x.State)
                .Include(x => x.Store)
                .ToList();

            var file = _excelService.ExportLocationsToExcel(locations);

            return File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Locations.xlsx");
        }
    }
}