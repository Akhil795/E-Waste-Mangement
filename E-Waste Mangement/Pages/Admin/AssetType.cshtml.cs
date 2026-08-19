//using DocumentFormat.OpenXml.Office2010.Excel;
using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class AssetTypeModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AssetTypeModel(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public AssetType Asset { get; set; }

        [BindProperty]
        public IFormFile? DocumentFile { get; set; }

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public List<SelectListItem> Locations { get; set; }
        public List<AssetType> AssetList { get; set; } = new();

        [BindProperty]
        public List<int> SelectedLocationIds { get; set; } = new();
        public void OnGet(int? id)//int? id
        {
            LoadDropdown();
            AssetList = _context.AssetTypes
           .Include(x => x.Location)   // if location used
           .ToList();

            if (id != null)// for edit
            {
                Asset = _context.AssetTypes.Find(id);
            }

            //AssetList = _context.AssetTypes
            //    .ToList();
        }

        public IActionResult OnPost()

        {
            // for image
            if (ImageFile != null)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png" };

                var ext = Path.GetExtension(ImageFile.FileName).ToLower();

                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("", "Only JPG, JPEG and PNG images are allowed.");
                }

                if (ImageFile.Length > 500 * 1024)
                {
                    ModelState.AddModelError("", "Image size should not exceed 500 KB.");
                }
            }

            //documents
            if (DocumentFile != null)
            {
                var allowed = new[]
                                {
                        ".jpg",".jpeg",".png",
                        ".pdf",".doc",".docx"
                    };

                var ext = Path.GetExtension(DocumentFile.FileName).ToLower();

                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("", "Invalid document type.");
                }

                if (DocumentFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "Document should be less than 5 MB.");
                }
            }


            if (!ModelState.IsValid)
            {
               

                LoadDropdown();
                AssetList = _context.AssetTypes
                    .Include(x => x.Location)
                    .ToList();
                return Page();
            }



            //to check duplicate
            bool duplicate = _context.AssetTypes.Any(x =>

                     x.Id != Asset.Id &&

                     x.AssetName!.Trim().ToLower() ==
                     Asset.AssetName!.Trim().ToLower()

                     &&

                     x.Make!.Trim().ToLower() ==
                     Asset.Make!.Trim().ToLower()

                     &&

                     x.Model!.Trim().ToLower() ==
                     Asset.Model!.Trim().ToLower()

            );

            if (duplicate)
            {
                TempData["Error"] = "Asset Type already exists.";

                LoadDropdown();

                AssetList = _context.AssetTypes
                    .Include(x => x.Location)
                    .ToList();

                return Page();
            }

            if (DocumentFile != null)
            {
                Asset.DocumentPath = SaveFile(DocumentFile, "docs");
            }

            if (ImageFile != null)
            {
                Asset.ImagePath = SaveFile(ImageFile, "images");
            }



            if (Asset.Id == 0)
            {
                Asset.AssetName = Asset.AssetName?.Trim();

                Asset.Make = Asset.Make?.Trim();

                Asset.Model = Asset.Model?.Trim();

                Asset.VendorName = Asset.VendorName?.Trim();

                Asset.VendorEmail = Asset.VendorEmail?.Trim();

                Asset.VendorAddress = Asset.VendorAddress?.Trim();

                _context.AssetTypes.Add(Asset);

                TempData["Success"] = "Asset Added Successfully!";
            }

            else
            {
                var existing = _context.AssetTypes
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == Asset.Id);

                if (existing != null)
                {
                    if (ImageFile != null)
                    {
                        DeleteFile(existing.ImagePath);

                        Asset.ImagePath = SaveFile(ImageFile, "images");
                    }
                    else
                    {
                        Asset.ImagePath = existing.ImagePath;
                    }

                    if (DocumentFile != null)
                    {
                        DeleteFile(existing.DocumentPath);

                        Asset.DocumentPath = SaveFile(DocumentFile, "docs");
                    }
                    else
                    {
                        Asset.DocumentPath = existing.DocumentPath;
                    }
                }

                _context.AssetTypes.Update(Asset);

                TempData["Success"] = "Asset Updated Successfully!";
            }

            //try
            //{
            //    _context.SaveChanges();
            //}
            //catch (Exception)
            //{
            //    TempData["Error"] = "Unable to save Asset Type.";

            //    LoadDropdown();

            //    AssetList = _context.AssetTypes
            //        .Include(x => x.Location)
            //        .ToList();

            //    return Page();
            //}

            //return RedirectToPage("./AssetType");

            try
            {
                _context.SaveChanges();

                // Save selected locations
                foreach (var locationId in SelectedLocationIds)
                {
                    _context.AssetTypeLocations.Add(new AssetTypeLocation
                    {
                        AssetTypeId = Asset.Id,
                        LocationId = locationId
                    });
                }

                _context.SaveChanges();
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to save Asset Type.";

                LoadDropdown();

                AssetList = _context.AssetTypes
                    .Include(x => x.Location)
                    .ToList();

                return Page();
            }

            return RedirectToPage("./AssetType");

        }

        public IActionResult OnGetDelete(int id)
        {
            var asset = _context.AssetTypes
                .FirstOrDefault(x => x.Id == id);

            if (asset == null)
            {
                TempData["Error"] = "Asset not found.";
                return RedirectToPage();
            }

            DeleteFile(asset.ImagePath);
            DeleteFile(asset.DocumentPath);

            _context.AssetTypes.Remove(asset);
            _context.SaveChanges();

            TempData["Success"] = "Asset deleted successfully.";

            return RedirectToPage();
        }

        //public void LoadDropdown()
        private void LoadDropdown()

        {
            Locations = _context.Locations
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.LocationName
                }).ToList();
        }

        //to save file and documents

        private string SaveFile(IFormFile file, string folderName)
        {
            file = file ?? throw new ArgumentNullException(nameof(file));
            string extension = Path.GetExtension(file.FileName).ToLower();

            string safeAssetName = (Asset.AssetName ?? "Asset")
            .Replace(" ", "_");

            string fileName =
                $"{safeAssetName}_{DateTime.Now:yyyyMMddHHmmss}{extension}";

            string folder = Path.Combine(_env.WebRootPath, "uploads", folderName);

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string fullPath = Path.Combine(folder, fileName);

            //using (var stream = new FileStream(fullPath, FileMode.Create))
            //{
            //    file.CopyTo(stream);
            //}

            try
            {
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
            }
            catch
            {
                throw new Exception("Unable to upload file.");
            }

            return "/uploads/" + folderName + "/" + fileName;
        }

        private void DeleteFile(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return;

            string fullPath = Path.Combine(_env.WebRootPath,
                filePath.TrimStart('/'));

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }


    }

}

