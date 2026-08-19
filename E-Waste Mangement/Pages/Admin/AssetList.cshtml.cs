using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        public List<SelectListItem> Stores { get; set; } = new();

        public void OnGet()
        {
            LoadData();
        }


        // DELETE
        public IActionResult OnGetDelete(int id)
        {
            var asset = _context.Assets
                .FirstOrDefault(x => x.Id == id);

            if (asset != null)
            {
                _context.Assets.Remove(asset);

                _context.SaveChanges();

                TempData["Success"] =
                    "Asset Deleted Successfully!";
            }

            return RedirectToPage();

        }

        //Active and Deactive status
        public IActionResult OnPostToggleStatus(int id)
        {
            var asset = _context.Assets
                .FirstOrDefault(x => x.Id == id);

            if (asset == null)
            {
                return NotFound();
            }

            if (asset.Status == "Active")
            {
                asset.Status = "Inactive";

                TempData["AssetStatusMessage"] =
                    "Asset Deactivated Successfully!";
            }
            else
            {
                asset.Status = "Active";

                TempData["AssetStatusMessage"] =
                    "Asset Activated Successfully!";
            }

            _context.SaveChanges();

            return RedirectToPage();
        }

        public IActionResult OnPostTransfer(
                int assetId,
                int toStoreId,
                string? remarks)
         {
            // Find the asset
            var asset = _context.Assets
                .FirstOrDefault(x => x.Id == assetId);

            if (asset == null)
            {
                return NotFound();
            }

            // Current store of the asset
            int fromStoreId = asset.StoreId;

            // Prevent transfer to the same store
            if (fromStoreId == toStoreId)
            {
                TempData["Error"] = "Asset is already in the selected store.";
                return RedirectToPage();
            }

            // Create transfer history
            var history = new AssetTransferHistory
            {
                AssetId = asset.Id,

                FromStoreId = fromStoreId,

                ToStoreId = toStoreId,

                Remarks = remarks,

                TransferDate = DateTime.Now
            };

            // Save history
            _context.AssetTransferHistories.Add(history);

            // Change current store of asset
            asset.StoreId = toStoreId;

            // Save both changes
            _context.SaveChanges();

            TempData["Success"] = "Asset transferred successfully!";

            return RedirectToPage();
        }

        // =====================================
        // TRANSFER HISTORY
        // =====================================
        public JsonResult OnGetTransferHistory(int assetId)
        {
            var history = _context.AssetTransferHistories
                .Where(x => x.AssetId == assetId)
                .Include(x => x.FromStore)
                .Include(x => x.ToStore)
                .OrderByDescending(x => x.TransferDate)
                .Select(x => new
                {
                    transferDate = x.TransferDate.ToString("dd-MM-yyyy HH:mm"),
                    fromStore = x.FromStore != null
                        ? x.FromStore.StoreName
                        : "-",
                    toStore = x.ToStore != null
                        ? x.ToStore.StoreName
                        : "-",
                    remarks = x.Remarks ?? "-"
                })
                .ToList();

            return new JsonResult(history);
        }

        private void LoadData()
        {
            Assets = _context.Assets
                .Include(x => x.AssetType)
                .Include(x => x.Store)
                .ToList();

            Stores = _context.Stores
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.StoreName
                })
                .ToList();
        }


        

    }

    
}