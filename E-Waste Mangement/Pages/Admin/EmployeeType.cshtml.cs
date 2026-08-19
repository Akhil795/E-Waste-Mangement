using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace E_Waste_Management.Pages.Admin
{
    public class EmployeeTypeModel : PageModel
    {
        private readonly AppDbContext _context;

        public EmployeeTypeModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EmployeeType EmployeeType { get; set; } = new();

        public List<EmployeeType> EmployeeTypeList { get; set; } = new();

        public void OnGet(int? id)
        {
            LoadData();

            if (id != null)
            {
                EmployeeType = _context.EmployeeTypes
                    .FirstOrDefault(x => x.Id == id);

                if (EmployeeType == null)
                {
                    EmployeeType = new EmployeeType();
                }
            }
        }

        public IActionResult OnPost()
        {
            Console.WriteLine("Employee OnPost Called");
            LoadData();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // ADD
            if (EmployeeType.Id == 0)
            {
                EmployeeType.CreatedDate = DateTime.Now;

                _context.EmployeeTypes.Add(EmployeeType);

                TempData["Success"] = "Employee Type Added Successfully!";
            }

            // UPDATE
            else
            {
                var dataInDb = _context.EmployeeTypes
                    .FirstOrDefault(x => x.Id == EmployeeType.Id);

                if (dataInDb != null)
                {
                    dataInDb.EmployeeTypeName = EmployeeType.EmployeeTypeName;

                    _context.EmployeeTypes.Update(dataInDb);

                    TempData["Success"] = "Employee Type Updated Successfully!";
                }
            }

            _context.SaveChanges();

            return RedirectToPage();
        }

        public IActionResult OnGetDelete(int id)
        {
            var data = _context.EmployeeTypes
                .FirstOrDefault(x => x.Id == id);

            if (data != null)
            {
                _context.EmployeeTypes.Remove(data);

                _context.SaveChanges();
            }

            return RedirectToPage();
        }

        private void LoadData()
        {
            EmployeeTypeList = _context.EmployeeTypes
                .OrderByDescending(x => x.Id)
                .ToList();
        }
    }
}