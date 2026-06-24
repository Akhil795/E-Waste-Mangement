using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace E_Waste_Management.Pages.Admin
{
    public class DeleteAssetModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteAssetModel(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int id)
        {
            var asset = _context.Assets.FirstOrDefault(x => x.Id == id);

            if (asset == null)
            {
                return NotFound();
            }

            _context.Assets.Remove(asset);

            _context.SaveChanges();

            TempData["Success"] = "Asset Deleted Successfully!";

            return RedirectToPage("/Admin/AssetList");
        }
    }
}