using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using E_Waste_Management.Data;
using E_Waste_Management.Models;

namespace E_Waste_Management.Pages.Admin
{
    public class CreateUserModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateUserModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public new CreateUser User { get; set; } = new CreateUser();

        public List<CreateUser> Users { get; set; } = new();

        public void OnGet()
        {
            Users = _context.Users.ToList();
        }

        public IActionResult OnPost() // Create Validation here
        {
           
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 🔒 Email unique check
            //if (_context.Users.Any(u => u.Email == User.Email))
            if (!string.IsNullOrEmpty(User.Email) && _context.Users.Any(u => u.Email == User.Email))
            {
                ModelState.AddModelError("User.Email", "Email already exists");
                return Page();
            }

            // 🔒 Mobile unique check
            //if (_context.Users.Any(u => u.Mobile == User.Mobile))
            if (!string.IsNullOrEmpty(User.Mobile) && _context.Users.Any(u => u.Mobile == User.Mobile))
            {
                ModelState.AddModelError("User.Mobile", "Mobile already exists");
                return Page();
            }

            _context.Users.Add(User);
            _context.SaveChanges();

            TempData["Success"] = "User Created Successfully!";

            return RedirectToPage();
        }
    }
}