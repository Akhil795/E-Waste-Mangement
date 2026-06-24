using DocumentFormat.OpenXml.Office2010.Excel;
using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class AssetListModel : PageModel
    {
        private readonly AppDbContext _context;

        public AssetListModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Asset> Assets { get; set; } = new();

        public void OnGet()
        {
            Assets = _context.Assets
                .Include(x => x.AssetType)
                .Include(x => x.Store)
                .ToList();

            
        }
        // DELETE
        //public IActionResult OnGetDelete(int id)
        //{
        //    var asset = _context.Assets
        //        .FirstOrDefault(x => x.Id == id);

        //    if (asset != null)
        //    {
        //        _context.Assets.Remove(asset);

        //        _context.SaveChanges();

        //        TempData["Success"] = "Asset Deleted Successfully!";
        //    }

        //    return RedirectToPage();

        //}

    }
}