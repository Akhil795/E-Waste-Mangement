//UserList
using E_Waste_Management.Data;
using E_Waste_Management.Models;
using E_Waste_Management.Services; // ✅ keep only ONE correct
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace E_Waste_Management.Pages.Admin
{
    public class UserListModel : PageModel
    {
        private readonly AppDbContext _context;       // ✅ ADD THIS
        private readonly ExcelServices _excelService;

        public UserListModel(AppDbContext context, ExcelServices excelService)
        {
            _context = context;
            _excelService = excelService;
        }

        public List<CreateUser> Users { get; set; } = new(); // ✅ ADD THIS

        public void OnGet()
        {
            Users = _context.Users.ToList(); // ✅ LOAD DATA
        }

        //To Export Excel
        public IActionResult OnGetExportExcel()
        {
            var users = _context.Users.ToList();

            var fileContent = _excelService.ExportUsersToExcel(users);

            return File(fileContent,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Users.xlsx");
        }
    }
}