using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using E_Waste_Management.Data;
using E_Waste_Management.Models;

namespace E_Waste_Management.Pages.Admin
{
    public class DepartmentModel : PageModel
    {
        private readonly AppDbContext _context;
        public DepartmentModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int Id { get; set; }

        //Bind input
        [BindProperty]
        [Required(ErrorMessage = "Please enter department")]
        
        public string? DeptName { get; set; }// ✅ nullable to fix warning
        //List From DB
        public List<Department> Departments { get; set; } = new();


        public void OnGet()//load data from DB
        {
            // Initial dummy data
            //Departments = new List<string>
            //{
            //    "CM(O&M-NG P/L)",
            //    "HR Department",
            //    "IT Department"
            //};
            Departments = _context.Departments.ToList();
        }
        public IActionResult OnPost()//Save data to DB
        {
            if (!ModelState.IsValid)
            {
                Departments = _context.Departments.ToList();
                return Page();
            }
            //int id =0;
            if (Id>0)//Edit
            {
                //int id = int.Parse(TempData["EditId"].ToString());
                //int id = int.Parse(TempData["EditId"]!.ToString());

                var dept = _context.Departments.Find(Id);
                if (dept != null)
                {
                    dept.DeptName = DeptName;
                    _context.SaveChanges();
                }
                TempData["Success"] = "Department Updated Successfully!";
            }
            else//Add
            {
                //To check Duplicate Department
                if(_context.Departments.Any(d => d.DeptName == DeptName))
                {
                    ModelState.AddModelError("DeptName", "Department already exists!");
                    Departments = _context.Departments.ToList();
                    return Page();
                }

                var dept = new Department
                {
                    DeptName = DeptName
                };
                _context.Departments.Add(dept);
                _context.SaveChanges();

                TempData["Success"] = "Department Added Successfully!";

            }
            Id = 0;
            return RedirectToPage(); //Redirect (clears form automatically)

        }
        //Delete 
        public IActionResult OnPostDelete(int id)
        {
            var dept = _context.Departments.Find(id);

            if (dept != null)
            {
                _context.Departments.Remove(dept);
                _context.SaveChanges();
            }

            return RedirectToPage();
        }
        //To Edit content
        public IActionResult OnGetEdit(int id)
        {
            var dept = _context.Departments.Find(id);

            if (dept != null)
            {
                DeptName = dept.DeptName;
                TempData["EditId"] = dept.Id;
            }

            Departments = _context.Departments.ToList();
            return Page();
        }

    }

    
}