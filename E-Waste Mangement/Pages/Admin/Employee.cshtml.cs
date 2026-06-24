using E_Waste_Management.Data;
using E_Waste_Management.Models;
using E_Waste_Management.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class EmployeeModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly ExcelServices _excelService;


        public EmployeeModel(AppDbContext context, ExcelServices excelService)
        {
            _context = context;
            _excelService = excelService;
        }

        [BindProperty]
        public Employee Employee { get; set; } = new();

        public List<SelectListItem> EmploymentTypes { get; set; } = new();
        public List<SelectListItem> EmployeeTypeList { get; set; } = new();
        public List<SelectListItem> Locations { get; set; } = new(); //taking data form Location and sublocation
        public List<SelectListItem> SubLocations { get; set; } = new();
        public List<Employee> EmployeeList { get; set; } = new();

        public List<Employee> GailEmployeeList { get; set; } = new();// for seprate list

        public List<Employee> CommonEmployeeList { get; set; } = new();
        public void LoadDropdowns()
        {
           
            EmployeeTypeList = _context.EmployeeTypes
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.EmployeeTypeName
                }).ToList();

            EmployeeList = _context.Employees
               .Include(x => x.EmployeeType)
               .ToList();

            Locations = _context.Locations
               .Select(x => new SelectListItem
               {
                   Value = x.Id.ToString(),
                   Text = x.LocationName
               }).ToList();

            SubLocations = _context.SubLocations
              .Select(x => new SelectListItem
              {
                  Value = x.Id.ToString(),
                  Text = x.SubLocationName
              }).ToList();

            //SubLocations = new List<SelectListItem>();
        }
        public void OnGet(int? id)
        {
            LoadDropdowns();

            //EmployeeList = _context.Employees
            //    .Include(e => e.EmployeeType)
            //    .Include(e => e.Location)
            //    .Include(e => e.SubLocation)
            //    .ToList();

            GailEmployeeList = _context.Employees
                .Include(e => e.EmployeeType)
                .Include(e => e.Location)
                .Include(e => e.SubLocation)
                .Where(e => e.EmployeeType.EmployeeTypeName == "GAIL EMPLOYEE")
                .ToList();

            CommonEmployeeList = _context.Employees
                .Include(e => e.EmployeeType)
                .Include(e => e.Location)
                .Include(e => e.SubLocation)
                .Where(e => e.EmployeeType.EmployeeTypeName.Contains("COMMON"))
                .ToList();

            Locations = _context.Locations
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.LocationName
                }).ToList();

            //SubLocations = new List<SelectListItem>(); // initially empty
            SubLocations = _context.SubLocations
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.SubLocationName
                }).ToList();

            // EDIT LOAD
            if (id != null)
            {
                Employee = _context.Employees
                    .FirstOrDefault(x => x.Id == id);

                if (Employee == null)
                {
                    Employee = new Employee();
                }
            }
        }


        public IActionResult OnPost()
        {
            //Console.WriteLine("POST HIT");

            LoadDropdowns();

            //EmployeeList = _context.Employees
            //    .Include(e => e.EmployeeType)
            //    .Include(e => e.Location)
            //    .Include(e => e.SubLocation)
            //    .ToList();

            GailEmployeeList = _context.Employees
                .Include(e => e.EmployeeType)
                .Include(e => e.Location)
                .Include(e => e.SubLocation)
                .Where(e => e.EmployeeType.EmployeeTypeName == "GAIL EMPLOYEE")
                .ToList();

            CommonEmployeeList = _context.Employees
                .Include(e => e.EmployeeType)
                .Include(e => e.Location)
                .Include(e => e.SubLocation)
                .Where(e => e.EmployeeType.EmployeeTypeName.Contains("COMMON"))
                .ToList();

            if ( !ModelState.IsValid)
            {
                return Page();
            }

            //Add

            if(Employee.Id ==0)
            {
                _context.Employees.Add(Employee);
                TempData["Success"] = "Employee Added Successfully!";
            }

            //Update

            else
            {
                var dataInDb = _context.Employees
                    .FirstOrDefault(x => x.Id == Employee.Id);

                if(dataInDb != null)
                {
                    dataInDb.Name = Employee.Name;
                    dataInDb.Designation = Employee.Designation;
                    dataInDb.Department = Employee.Department;
                    dataInDb.Email = Employee.Email;
                    dataInDb.Mobile = Employee.Mobile;
                    dataInDb.CPFNo = Employee.CPFNo;
                    dataInDb.Grade = Employee.Grade;
                    dataInDb.DateOfBirth = Employee.DateOfBirth;
                    dataInDb.JoiningDate = Employee.JoiningDate;
                    dataInDb.LocationId = Employee.LocationId;
                    dataInDb.SubLocationId = Employee.SubLocationId;
                    dataInDb.EmployeeTypeId = Employee.EmployeeTypeId;

                    _context.Employees.Update(dataInDb);

                    TempData["Success"] = "Employee Updated Successfully!";

                }
            }
            _context.SaveChanges();

            return RedirectToPage();
        }

        // ================= DELETE =================

        public IActionResult OnGetDelete(int id)
        {
            var employee = _context.Employees
                .FirstOrDefault(x => x.Id == id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);

                _context.SaveChanges();

                TempData["Success"] = "Employee Deleted Successfully!";
            }

            return RedirectToPage();
        }


        // to export excel sheet
        public IActionResult OnGetExportExcel()
        {
            var employees = _context.Employees
            .Include(e => e.Location)
            .Include(e => e.SubLocation)
            .ToList();

            var fileContent = _excelService.ExportEmployeesToExcel(employees);

            return File(fileContent,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Employees.xlsx");
        }
        // 🔥 AJAX for SubLocation
        public JsonResult OnGetSubLocations(int locationId)
        {
            var data = _context.SubLocations
                .Where(x => x.LocationId == locationId)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.SubLocationName
                }).ToList();

            return new JsonResult(data);
        }

    }
}
