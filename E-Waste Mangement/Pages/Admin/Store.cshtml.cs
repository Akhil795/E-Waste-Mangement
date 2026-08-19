using ClosedXML.Excel;
using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class StoreModel : PageModel
    {
        private readonly AppDbContext _context;

        public StoreModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Store Store { get; set; } = new();

        public List<Store> StoreList { get; set; } = new();

        public List<SelectListItem> States { get; set; } = new();

        //-----------------------------------------
        // Load Dropdown
        //-----------------------------------------
        private void LoadDropdown()
        {
            States = _context.States
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.StateName
                })
                .ToList();
        }

        //-----------------------------------------
        // GET
        //-----------------------------------------
        public void OnGet(int? id)
        {
            LoadDropdown();

            StoreList = _context.Stores
                .Include(x => x.State)
                .OrderByDescending(x => x.Id)
                .ToList();

            // Edit
            if (id != null)
            {
                Store = _context.Stores
                    .FirstOrDefault(x => x.Id == id) ?? new Store();
            }
        }

        //-----------------------------------------
        // ADD / UPDATE
        //-----------------------------------------
        public IActionResult OnPost()
        {
            LoadDropdown();

            if (!ModelState.IsValid)
            {
                OnGet(null);
                return Page();
            }

            // Duplicate Check
            bool exists = _context.Stores.Any(x =>
                x.StoreName == Store.StoreName &&
                x.StateId == Store.StateId &&
                x.Id != Store.Id);

            if (exists)
            {
                ModelState.AddModelError("", "Store already exists.");

                OnGet(null);

                return Page();
            }

            // ADD
            if (Store.Id == 0)
            {
                _context.Stores.Add(Store);

                TempData["Success"] = "Store Added Successfully!";
            }
            else
            {
                var storeInDb = _context.Stores.FirstOrDefault(x => x.Id == Store.Id);

                if (storeInDb != null)
                {
                    storeInDb.StoreName = Store.StoreName;
                    storeInDb.StateId = Store.StateId;
                    storeInDb.Remarks = Store.Remarks;

                    _context.Stores.Update(storeInDb);

                    TempData["Success"] = "Store Updated Successfully!";
                }
            }

            _context.SaveChanges();

            return RedirectToPage();
        }

        //-----------------------------------------
        // DELETE
        //-----------------------------------------
        public IActionResult OnGetDelete(int id)
        {
            var store = _context.Stores.Find(id);

            if (store != null)
            {
                _context.Stores.Remove(store);

                _context.SaveChanges();

                TempData["Success"] = "Store Deleted Successfully!";
            }

            return RedirectToPage();
        }

        //-----------------------------------------
        // EXPORT EXCEL
        //-----------------------------------------
        public IActionResult OnGetExportExcel()
        {
            var stores = _context.Stores
                .Include(x => x.State)
                .ToList();

            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Stores");

            ws.Cell(1, 1).Value = "State";
            ws.Cell(1, 2).Value = "Store";
            ws.Cell(1, 3).Value = "Remarks";

            int row = 2;

            foreach (var item in stores)
            {
                ws.Cell(row, 1).Value = item.State?.StateName;
                ws.Cell(row, 2).Value = item.StoreName;
                ws.Cell(row, 3).Value = item.Remarks;

                row++;
            }

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Stores.xlsx");
        }
    }
}