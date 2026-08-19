using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class AssetModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AssetModel(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public Asset Asset { get; set; } = new();

        [BindProperty] public IFormFile? AssetImage { get; set; }
        [BindProperty] public IFormFile? SerialImage { get; set; }
        [BindProperty] public IFormFile? QrImage { get; set; }

        //public List<SelectListItem> AssetTypeList { get; set; }
        public List<SelectListItem> AssetTypeList { get; set; } = new();
        public List<SelectListItem> Stores { get; set; }
        public List<SelectListItem> Makes { get; set; }
        public List<SelectListItem> Models { get; set; }
        public List<Asset> AssetList { get; set; } = new();
        public void OnGet(int? id)
        {
            LoadDropdowns();

            if (id.HasValue)
            {
                Asset = _context.Assets.FirstOrDefault(x => x.Id == id);
            }
            else
            {
                Asset = new Asset();


            }   
        }
        public IActionResult OnPost()
        {
            LoadDropdowns();

            AssetList = _context.Assets
           .Include(x => x.Store)
           .Include(x => x.AssetType)
           .ToList();
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // EDIT CASE
            if (Asset.Id > 0)
            {
                var existingAsset = _context.Assets.FirstOrDefault(x => x.Id == Asset.Id);

                if (existingAsset == null)
                {
                    return NotFound();
                }

                // UPDATE VALUES
                existingAsset.AssetTypeId = Asset.AssetTypeId;
                existingAsset.Make = Asset.Make;
                existingAsset.Model = Asset.Model;
                existingAsset.StoreId = Asset.StoreId;
                existingAsset.SerialNo = Asset.SerialNo;
                existingAsset.CompanyCode = Asset.CompanyCode;
                existingAsset.PlantCode = Asset.PlantCode;
                existingAsset.SapAssetId = Asset.SapAssetId;
                existingAsset.Acquisition = Asset.Acquisition;
                existingAsset.Remarks = Asset.Remarks;

                // UPDATE IMAGES ONLY IF NEW IMAGE SELECTED

                if (AssetImage != null)
                {
                    existingAsset.AssetImage = UploadFile(AssetImage);
                }

                if (SerialImage != null)
                {
                    existingAsset.SerialImage = UploadFile(SerialImage);
                }

                if (QrImage != null)
                {
                    existingAsset.QrImage = UploadFile(QrImage);
                }

                _context.SaveChanges();

                TempData["Success"] = "Asset Updated Successfully!";
            }

            // ADD NEW CASE
            else
            {
                Asset.AssetImage = UploadFile(AssetImage);
                Asset.SerialImage = UploadFile(SerialImage);
                Asset.QrImage = UploadFile(QrImage);

                var assetType = _context.AssetTypes
                    .FirstOrDefault(x => x.Id == Asset.AssetTypeId);

                if (assetType != null)
                {
                    Asset.AssetName = assetType.AssetName;
                    //Asset.AssetTypeId = assetType.AssetTypeId;

                }

                _context.Assets.Add(Asset);

                _context.SaveChanges();

             
            }

            return RedirectToPage("/Admin/AssetList");
            //return RedirectToPage("/Admin/Asset");

        }

        private string? UploadFile(IFormFile? file)
        {
            if (file == null)
                return null;

            string folder = Path.Combine(
                _env.WebRootPath,
                "uploads",
                "assets"
            );

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName =
                Guid.NewGuid().ToString() +
                Path.GetExtension(file.FileName);

            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "/uploads/assets/" + fileName;
        }

        private void LoadDropdowns()
        {
            // Asset Type
            //AssetTypeList = _context.AssetTypes
            //    .Select(x => new SelectListItem
            //    {
            //        Value = x.Id.ToString(),
            //        Text = x.AssetName
            //    })
            //    .ToList();
            AssetTypeList = _context.AssetTypes
                  .ToList()
                  .GroupBy(x => x.AssetName)
                  //.GroupBy(x =>x.AssetTypeId)
                  .Select(g => g.First())
                  .Select(x => new SelectListItem
                  {
                      //Value = x.AssetName,
                      Value = x.Id.ToString(),
                      Text = x.AssetName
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

            // Store
            Stores = _context.Stores
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.StoreName
                })
                .ToList();
        }

       
        public JsonResult OnGetMakes(int id)
        {
            var assetName = _context.AssetTypes
                .Where(x => x.Id == id)
                .Select(x => x.AssetName)
                .FirstOrDefault();

            var makes = _context.AssetTypes
                .Where(x => x.AssetName == assetName)
                .Select(x => x.Make)
                .Distinct()
                .ToList();

            return new JsonResult(makes);
        }
       
        public JsonResult OnGetModels(string make)
        {
            var models = _context.AssetTypes
                .Where(x => x.Make == make)
                .Select(x => x.Model)
                .Distinct()
                .ToList();

            return new JsonResult(models);
        }
    }
}
