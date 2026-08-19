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

        public LocationModel(
            AppDbContext context,
            ExcelServices excelService)
        {
            _context = context;
            _excelService = excelService;
        }

        // ============================
        // FORM
        // ============================

        [BindProperty]
        public Location Location { get; set; } = new Location();

        // ============================
        // LOCATION LIST
        // ============================

        public List<Location> LocationList { get; set; } = new List<Location>();

        // ============================
        // DROPDOWNS
        // ============================

        public List<SelectListItem> States { get; set; } = new List<SelectListItem>();

        public List<SelectListItem> Stores { get; set; } = new List<SelectListItem>();


        // ==========================================================
        // GET
        // ==========================================================

        public void OnGet(int? id)
        {
            LoadDropdowns();

            // ----------------------------------------
            // EDIT MODE
            // ----------------------------------------

            if (id.HasValue)
            {
                Location = _context.Locations
                    .FirstOrDefault(x => x.Id == id.Value)
                    ?? new Location();
            }

            // ----------------------------------------
            // LOAD LOCATION LIST
            // ----------------------------------------

            LoadLocationList();
        }


        // ==========================================================
        // POST - ADD / UPDATE
        // ==========================================================

        public IActionResult OnPost()
        {
            // ----------------------------------------
            // VALIDATION
            // ----------------------------------------

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                LoadLocationList();

                return Page();
            }


            // ----------------------------------------
            // ADD
            // ----------------------------------------

            if (Location.Id == 0)
            {
                _context.Locations.Add(Location);

                TempData["Success"] =
                    "Location added successfully.";
            }

            // ----------------------------------------
            // UPDATE
            // ----------------------------------------

            else
            {
                var existingLocation = _context.Locations
                    .FirstOrDefault(x => x.Id == Location.Id);

                if (existingLocation == null)
                {
                    TempData["Error"] =
                        "Location not found.";

                    return RedirectToPage();
                }

                existingLocation.LocationName =
                    Location.LocationName;

                existingLocation.LocationAddress =
                    Location.LocationAddress;

                existingLocation.StateId =
                    Location.StateId;

                existingLocation.StoreId =
                    Location.StoreId;

                existingLocation.GSTNo =
                    Location.GSTNo;

                existingLocation.PlantCode =
                    Location.PlantCode;

                existingLocation.GLCode =
                    Location.GLCode;

                existingLocation.ContactPerson =
                    Location.ContactPerson;

                existingLocation.Remarks =
                    Location.Remarks;

                TempData["Success"] =
                    "Location updated successfully.";
            }


            // ----------------------------------------
            // SAVE
            // ----------------------------------------

            try
            {
                _context.SaveChanges();
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Unable to save Location.";

                LoadDropdowns();
                LoadLocationList();

                return Page();
            }


            return RedirectToPage();
        }


        // ==========================================================
        // DELETE
        // ==========================================================

        public IActionResult OnGetDelete(int id)
        {
            var location = _context.Locations
                .FirstOrDefault(x => x.Id == id);

            if (location == null)
            {
                TempData["Error"] =
                    "Location not found.";

                return RedirectToPage();
            }

            try
            {
                _context.Locations.Remove(location);

                _context.SaveChanges();

                TempData["Success"] =
                    "Location deleted successfully.";
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Unable to delete Location. It may be in use by another record.";
            }

            return RedirectToPage();
        }


        // ==========================================================
        // LOAD LOCATION LIST
        // ==========================================================

        private void LoadLocationList()
        {
            LocationList = _context.Locations
                .Include(x => x.State)
                .Include(x => x.Store)
                .OrderBy(x => x.LocationName)
                .ToList();
        }


        // ==========================================================
        // LOAD DROPDOWNS
        // ==========================================================

        private void LoadDropdowns()
        {
            States = _context.States
                .OrderBy(x => x.StateName)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.StateName
                })
                .ToList();


            Stores = _context.Stores
                .OrderBy(x => x.StoreName)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.StoreName
                })
                .ToList();
        }


        // ==========================================================
        // EXPORT EXCEL
        // ==========================================================

        public IActionResult OnGetExportExcel()
        {
            var locations = _context.Locations
                .Include(x => x.State)
                .Include(x => x.Store)
                .OrderBy(x => x.LocationName)
                .ToList();

            var file =
                _excelService.ExportLocationsToExcel(locations);

            return File(
                file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Locations.xlsx");
        }
    }
}



//using E_Waste_Management.Data;
//using E_Waste_Management.Models;
//using E_Waste_Management.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;

//namespace E_Waste_Management.Pages.Admin
//{
//    public class LocationModel : PageModel
//    {
//        private readonly AppDbContext _context;
//        private readonly ExcelServices _excelService;

//        public LocationModel(AppDbContext context, ExcelServices excelService)
//        {
//            _context = context;
//            _excelService = excelService;
//        }

//        [BindProperty]
//        public Location Location { get; set; }
//        public List<Location> LocationList { get; set; } = new();

//        public List<SelectListItem> States { get; set; }
//        public List<SelectListItem> Stores { get; set; }

//        public void OnGet(int? id)
//        {
//            LoadDropdowns();
//            if (id != null)
//            {
//                Location = _context.Locations
//                    .FirstOrDefault(x => x.Id == id);

//                if (Location == null)
//                {
//                    Location = new Location();
//                }
//            }
//            //LocationList = _context.Locations
//            //.Include(x => x.State)
//            //.Include(x => x.Store)
//            //.ToList();

//            LocationList = _context.Locations.ToList();

//            Console.WriteLine("Count = " + LocationList.Count);
//        }

//        public IActionResult OnPost()
//        {
//            if (!ModelState.IsValid)
//            {
//                LoadDropdowns();
//                return Page();
//            }

//            if (Location.Id == 0)
//            {
//                _context.Locations.Add(Location);

//                TempData["Success"] = "Location Added Successfully!";
//            }
//            else
//            {
//                _context.Locations.Update(Location);

//                TempData["Success"] = "Location Updated Successfully!";
//            }

//            _context.SaveChanges();
//            return RedirectToPage();
//        }

//        public void LoadDropdowns()
//        {
            
//            States = _context.States
//                .Select(x => new SelectListItem
//                {
//                    Value = x.Id.ToString(),
//                    Text = x.StateName
//                }).ToList();

//            Stores = _context.Stores
//                .Select(x => new SelectListItem
//                {
//                    Value = x.Id.ToString(),
//                    Text = x.StoreName
//                }).ToList();
//        }
       
//        public IActionResult OnGetExportExcel()
//        {
//            var locations = _context.Locations
//                .Include(x => x.State)
//                .Include(x => x.Store)
//                .ToList();

//            var file = _excelService.ExportLocationsToExcel(locations);

//            return File(file,
//                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                "Locations.xlsx");
//        }
//    }
//}