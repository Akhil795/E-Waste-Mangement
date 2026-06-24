using E_Waste_Management.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace E_Waste_Management.Pages.Admin
{
    public class DeleteAssetTypeModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteAssetTypeModel(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int id)
        {
            var data = _context.AssetTypes.Find(id);

            if (data != null)
            {
                _context.AssetTypes.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToPage("/Admin/AssetType");
        }
    }
}