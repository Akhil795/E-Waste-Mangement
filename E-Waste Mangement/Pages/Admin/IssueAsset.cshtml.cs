// ==========================
// IssueAsset.cshtml.cs
// ==========================

using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_Waste_Management.Pages.Admin
{
    public class IssueAssetModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public IssueAssetModel(AppDbContext context,IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public IssueMaster? IssueMaster { get; set; }

        [BindProperty]
        public List<IssueDetail> IssueDetails { get; set; } = new();

        [BindProperty]
        public IFormFile? RequisitionFile { get; set; }

        public List<SelectListItem> Employees { get; set; }

        public List<SelectListItem> AssetTypes { get; set; }

        public List<SelectListItem> Makes { get; set; }
        public List<SelectListItem> Models { get; set; }
        public List<SelectListItem> Serial { get; set; }

        public void OnGet()
        {
            LoadDropdown();

            Makes = new List<SelectListItem>();

            Models = new List<SelectListItem>();

            Serial = new List<SelectListItem>();
            
        }

        public IActionResult OnPost()
        {
            LoadDropdown();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Upload File
            if (RequisitionFile != null)
            {
                string fileName = Guid.NewGuid() +
                                  Path.GetExtension(RequisitionFile.FileName);

                string folder = Path.Combine(
                    _env.WebRootPath,
                    "uploads/requisition");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    RequisitionFile.CopyTo(stream);
                }

                IssueMaster.RequisitionFile =
                    "/uploads/requisition/" + fileName;
            }

            // Save Master
            _context.IssueMasters.Add(IssueMaster);
            _context.SaveChanges();

            // Save Details
            foreach (var item in IssueDetails)
            {
                item.IssueMasterId = IssueMaster.Id;
                item.Status = "Issued";

                _context.IssueDetails.Add(item);

                // Update Asset Status
                var asset = _context.Assets
                    .FirstOrDefault(x => x.Id == item.AssetId);

                if (asset != null)
                {
                    asset.Status = "Issued";
                }
            }

            _context.SaveChanges();

            TempData["Success"] = "Asset Issued Successfully!";

            return RedirectToPage();
        }

      
        private void LoadDropdown()
        {
            Employees = _context.Employees
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();

            AssetTypes = _context.AssetTypes
                .Select(x => x.AssetName)
                .Distinct()
                .Select(x => new SelectListItem
                {
                    Value = x,
                    Text = x
                }).ToList();

            Makes = _context.AssetTypes
                .ToList()
                .GroupBy(x => x.Make)
                .Select(g => g.First())
                .Select(x => new SelectListItem
                {
                    Value = x.Make,
                    Text = x.Make
                }).ToList();

            // Model
            Models = _context.AssetTypes
                .GroupBy(x => x.Model)
                .Select(g => new SelectListItem
                {
                    Value = g.Key,
                    Text = g.Key
                })
                .ToList();

            // Serial
            //Serial = _context.AssetTypes
            //    .GroupBy(x => x.)

        }

        public JsonResult OnGetMakes(string assetType)
        {
            var makes = _context.AssetTypes
                .Where(x => x.AssetName == assetType)
                .Select(x => x.Make)
                .Distinct()
                .ToList();

            return new JsonResult(makes);
        }

        public JsonResult OnGetModels(string assetType, string make)
        {
            var models = _context.AssetTypes
                .Where(x => x.AssetName == assetType &&
                            x.Make == make)
                .Select(x => x.Model)
                .Distinct()
                .ToList();
            
            return new JsonResult(models);
        }

        public JsonResult OnGetSerialNo(string assetType,
                                string make,
                                string model)
        {
            var serialNo = _context.Assets
                .Where(x => x.AssetType.AssetName == assetType
                         && x.Make == make
                         && x.Model == model
                         && x.Status == "Available")
                .Select(x => x.SerialNo)
                .FirstOrDefault();

            return new JsonResult(serialNo);
        }
    }
}