// ==========================
// IssueAsset.cshtml.cs
// ==========================

using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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

            if (IssueMaster == null)
            {
                TempData["Error"] = "Issue information is missing.";
                return Page();
            }

            if (IssueDetails == null || IssueDetails.Count == 0)
            {
                TempData["Error"] = "Please add at least one asset.";
                return Page();
            }

            try
            {
                // ==========================================
                // UPLOAD REQUISITION
                // ==========================================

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


                // ==========================================
                // SAVE ISSUE MASTER FIRST
                // ==========================================

                if (IssueMaster.IssueDate == default)
                {
                    IssueMaster.IssueDate = DateTime.Now;
                }

                _context.IssueMasters.Add(IssueMaster);

                _context.SaveChanges();


                // ==========================================
                // PROCESS EACH ASSET
                // ==========================================

                foreach (var item in IssueDetails)
                {
                    // Find actual asset using AssetId
                    var asset = _context.Assets
                        .Include(x => x.AssetType)
                        .FirstOrDefault(x => x.Id == item.AssetId);

                    if (asset == null)
                    {
                        TempData["Error"] =
                            $"Asset not found for Asset ID: {item.AssetId}";

                        return Page();
                    }


                    // ==========================================
                    // CHECK AVAILABILITY
                    // ==========================================

                    if (asset.Availability != "Available")
                    {
                        TempData["Error"] =
                            $"Serial No. {asset.SerialNo} is already allotted.";

                        return Page();
                    }


                    // ==========================================
                    // GET ACTUAL ASSET INFORMATION
                    // ==========================================

                    item.IssueMasterId = IssueMaster.Id;

                    item.AssetId = asset.Id;

                    item.Status = "Issued";

                    item.Availability = "Allotted";

                    item.SerialNo = asset.SerialNo;

                    item.SapAssetId = asset.SapAssetId;

                    item.MakeName = asset.Make;

                    item.ModelName = asset.Model;

                    if (asset.AssetType != null)
                    {
                        item.AssetType = asset.AssetType.AssetName;
                    }


                    // ==========================================
                    // UPDATE ASSET AVAILABILITY
                    // ==========================================

                    asset.Availability = "Allotted";


                    // ==========================================
                    // ADD ISSUE DETAIL
                    // ==========================================

                    _context.IssueDetails.Add(item);
                }


                // ==========================================
                // SAVE EVERYTHING
                // ==========================================

                _context.SaveChanges();


                TempData["Success"] =
                    "Asset Issued Successfully!";

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                TempData["Error"] =
                    ex.InnerException?.InnerException?.Message
                    ?? ex.InnerException?.Message
                    ?? ex.Message;

                return Page();
            }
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

        // ==========================================
        // GET AVAILABLE SERIAL NUMBERS
        // ==========================================
        public JsonResult OnGetSerialNo(
            string assetType,
            string make,
            string model)
        {
            var assets = _context.Assets
                .Include(x => x.AssetType)
                .Where(x =>
                    x.AssetType != null &&
                    x.AssetType.AssetName == assetType &&
                    x.Make == make &&
                    x.Model == model &&
                    x.Availability == "Available")
                .Select(x => new
                {
                    assetId = x.Id,
                    serialNo = x.SerialNo,
                    sapAssetId = x.SapAssetId
                })
                .ToList();

            return new JsonResult(assets);
        }

        //to get employe details when we select employee name 
        public JsonResult OnGetEmployeeDetails(int id)
        {
            var employee = _context.Employees
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    name = x.Name,
                    designation = x.Designation,
                    department = x.Department,
                    location = x.Location != null
                        ? x.Location.LocationName
                        : "",
                    cpfNo = x.CPFNo
                })
                .FirstOrDefault();

            return new JsonResult(employee);
        }

    }
}