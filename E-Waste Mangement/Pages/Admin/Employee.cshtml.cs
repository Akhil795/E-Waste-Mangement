using E_Waste_Management.Models.ViewModels;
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

        //[BindProperty]
        //public Employee Employee { get; set; } = new();

        [BindProperty]
        public GailEmployeeVM GailEmployee { get; set; } = new();

        [BindProperty]
        public CommonEmployeeVM CommonEmployee { get; set; } = new();

        //public List<SelectListItem> EmploymentTypes { get; set; } = new();
        public List<SelectListItem> EmployeeTypeList { get; set; } = new();
        public List<SelectListItem> Locations { get; set; } = new(); //taking data form Location and sublocation
        public List<SelectListItem> SubLocations { get; set; } = new();
        public List<Employee> EmployeeList { get; set; } = new();

        public List<Employee> GailEmployeeList { get; set; } = new();// for seprate list

        public List<Employee> CommonEmployeeList { get; set; } = new();

        public bool IsEdit { get; set; }

        public string EditEmployeeType { get; set; } = "";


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
                IsEdit = true;

                var emp = _context.Employees.FirstOrDefault(x => x.Id == id);

                if (emp != null)
                {
                    var empType = _context.EmployeeTypes
                        .FirstOrDefault(x => x.Id == emp.EmployeeTypeId);

                    if (empType != null && empType.EmployeeTypeName == "GAIL EMPLOYEE")
                    {
                        EditEmployeeType = "GAIL";

                        GailEmployee = new GailEmployeeVM
                        {
                            Id = emp.Id,
                            EmployeeTypeId = emp.EmployeeTypeId,
                            Name = emp.Name,
                            Designation = emp.Designation,
                            Department = emp.Department,
                            Email = emp.Email,
                            Mobile = emp.Mobile,
                            CPFNo = emp.CPFNo,
                            Grade = emp.Grade,
                            DateOfBirth = emp.DateOfBirth,
                            JoiningDate = emp.JoiningDate,
                            LocationId = emp.LocationId,
                            SubLocationId = emp.SubLocationId
                        };
                    }
                    else
                    {
                        EditEmployeeType = "COMMON";
                        CommonEmployee = new CommonEmployeeVM
                        {
                            Id = emp.Id,
                            EmployeeTypeId = emp.EmployeeTypeId,
                            Name = emp.Name,
                            Designation = emp.Designation,
                            Department = emp.Department,
                            HODCPFNo = emp.HODCPFNo,
                            HODName = emp.HODName,
                            HODDesignation = emp.HODDesignation,
                            HODDepartment = emp.HODDepartment,
                            JoiningDate = emp.JoiningDate
                        };
                    }
                }
            }
        }

        public IActionResult OnPostSaveGail()
        {
            //throw new Exception("OnPostSaveGail HIT");
            Console.WriteLine("OnPostSaveGail HIT");
            LoadDropdowns();

            // Remove all validation for CommonEmployee
            ModelState.Clear();

            if (!TryValidateModel(GailEmployee, nameof(GailEmployee)))
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                LoadDropdowns();
                return Page();
            }

            Employee emp = new Employee
            {
                EmployeeTypeId = GailEmployee.EmployeeTypeId,
                Name = GailEmployee.Name,
                Designation = GailEmployee.Designation,
                Department = GailEmployee.Department,
                Email = GailEmployee.Email,
                Mobile = GailEmployee.Mobile,
                CPFNo = GailEmployee.CPFNo,
                Grade = GailEmployee.Grade,
                DateOfBirth = GailEmployee.DateOfBirth,
                JoiningDate = GailEmployee.JoiningDate,
                LocationId = GailEmployee.LocationId,
                SubLocationId = GailEmployee.SubLocationId,
                CreatedOn = DateTime.Now
            };

            if (GailEmployee.Id == 0)
            {
                _context.Employees.Add(emp);

                TempData["Success"] = "Employee Added Successfully";
            }
            else
            {
                var data = _context.Employees
                    .FirstOrDefault(x => x.Id == GailEmployee.Id);

                if (data != null)
                {
                    data.EmployeeTypeId = GailEmployee.EmployeeTypeId;
                    data.Name = GailEmployee.Name;
                    data.Designation = GailEmployee.Designation;
                    data.Department = GailEmployee.Department;
                    data.Email = GailEmployee.Email;
                    data.Mobile = GailEmployee.Mobile;
                    data.CPFNo = GailEmployee.CPFNo;
                    data.Grade = GailEmployee.Grade;
                    data.DateOfBirth = GailEmployee.DateOfBirth;
                    data.JoiningDate = GailEmployee.JoiningDate;
                    data.LocationId = GailEmployee.LocationId;
                    data.SubLocationId = GailEmployee.SubLocationId;

                    _context.Employees.Update(data);

                    TempData["Success"] = "Employee Updated Successfully";
                }
            }

            _context.SaveChanges();


            //TempData["Success"] = "GAIL Employee Saved Successfully.";

            return RedirectToPage();
        }

        //for common employee 

        public IActionResult OnPostSaveCommon()
        {
          
            Console.WriteLine("OnPostSaveCommon HIT");
            LoadDropdowns();

            // Remove all validation for GailEmployee
            // Clear ALL validation
            ModelState.Clear();

            // Validate ONLY CommonEmployee
            if (!TryValidateModel(CommonEmployee, nameof(CommonEmployee)))
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                LoadDropdowns();
                return Page();
            }

            Console.WriteLine("Creating Employee Object");

            Employee emp = new Employee
            {
                EmployeeTypeId = CommonEmployee.EmployeeTypeId,
                Name = CommonEmployee.Name,
                Designation = CommonEmployee.Designation,
                Department = CommonEmployee.Department,
                HODCPFNo = CommonEmployee.HODCPFNo,
                HODName = CommonEmployee.HODName,
                HODDesignation = CommonEmployee.HODDesignation,
                HODDepartment = CommonEmployee.HODDepartment,
                JoiningDate = CommonEmployee.JoiningDate,
                CreatedOn = DateTime.Now
            };

            Console.WriteLine("EmployeeTypeId = " + emp.EmployeeTypeId);

            if (CommonEmployee.Id == 0)
            {
                Console.WriteLine("Adding Employee");

                _context.Employees.Add(emp);

                TempData["Success"] = "Employee Added Successfully";
            }
            else
            {
                Console.WriteLine("Updating Employee");

                var data = _context.Employees
                    .FirstOrDefault(x => x.Id == CommonEmployee.Id);

                if (data != null)
                {
                    data.EmployeeTypeId = CommonEmployee.EmployeeTypeId;
                    data.Name = CommonEmployee.Name;
                    data.Designation = CommonEmployee.Designation;
                    data.Department = CommonEmployee.Department;
                    data.HODCPFNo = CommonEmployee.HODCPFNo;
                    data.HODName = CommonEmployee.HODName;
                    data.HODDesignation = CommonEmployee.HODDesignation;
                    data.HODDepartment = CommonEmployee.HODDepartment;
                    data.JoiningDate = CommonEmployee.JoiningDate;

                    _context.Employees.Update(data);

                    TempData["Success"] = "Employee Updated Successfully";
                }
            }

            Console.WriteLine("Before SaveChanges");

            _context.SaveChanges();

            Console.WriteLine("After SaveChanges");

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

        public IActionResult OnGetExportGailExcel()
        {
            //var employees = _context.Employees
            //    .Include(e => e.Location)
            //    .Include(e => e.SubLocation)
            //    .Include(e => e.EmployeeType)
            //    .Where(e => e.EmployeeType.EmployeeTypeName == "GAIL EMPLOYEE")
            //    .ToList();
            var gailTypeId = _context.EmployeeTypes
                .Where(x => x.EmployeeTypeName == "GAIL EMPLOYEE")
                .Select(x => x.Id)
                .FirstOrDefault();

            var employees = _context.Employees
                .Include(e => e.Location)
                .Include(e => e.SubLocation)
                .Where(e => e.EmployeeTypeId == gailTypeId)
                .ToList();

            var fileContent = _excelService.ExportEmployeesToExcel(employees);

            return File(
                fileContent,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "GAIL_Employees.xlsx");
        }

        public IActionResult OnGetExportCommonExcel()
        {
            var commonTypeId = _context.EmployeeTypes
                .Where(x => x.EmployeeTypeName.Contains("COMMON"))
                .Select(x => x.Id)
                .FirstOrDefault();

            var employees = _context.Employees
                .Include(e => e.Location)
                .Include(e => e.SubLocation)
                .Where(e => e.EmployeeTypeId == commonTypeId)
                .ToList();

            //var employees = _context.Employees
            //    .Include(e => e.Location)
            //    .Include(e => e.SubLocation)
            //    .Include(e => e.EmployeeType)
            //    .Where(e => e.EmployeeType.EmployeeTypeName.Contains("COMMON"))
            //    .ToList();

            var fileContent = _excelService.ExportEmployeesToExcel(employees);

            return File(
                fileContent,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Common_Employees.xlsx");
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
