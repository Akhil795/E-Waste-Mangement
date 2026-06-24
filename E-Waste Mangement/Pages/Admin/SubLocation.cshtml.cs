using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class SubLocationModel : PageModel
    {
        private readonly AppDbContext _context;

        public SubLocationModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SubLocation SubLocation { get; set; }

        public List<SelectListItem> Locations { get; set; }

        public List<SubLocation> SubLocationList { get; set; }

        public void OnGet()
        {
            LoadDropdown();
            LoadList();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadDropdown();
                LoadList();
                return Page();
            }
            //Console.WriteLine("BUTTON CLICKED");

            _context.SubLocations.Add(SubLocation);
            _context.SaveChanges();

            TempData["Success"] = "Sub Location Added Successfully!";

            return RedirectToPage();
        }

        public void LoadDropdown()
        {
            Locations = _context.Locations
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.LocationName
                }).ToList();
        }

        public void LoadList()
        {
            SubLocationList = _context.SubLocations
                .Select(x => new SubLocation
                {
                    Id = x.Id,
                    SubLocationName = x.SubLocationName,
                    Remarks = x.Remarks,
                    Location = x.Location
                }).ToList();
            //SubLocationList = _context.SubLocations
            //    .Include(x => x.Location)   // 🔥 THIS LINE FIXES YOUR ISSUE
            //    .ToList();
        }
    }
}