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

        public List<SelectListItem> Locations { get; set; }
        public List<AssetType> AssetList { get; set; } = new();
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
            
            if (!ModelState.IsValid)
            {
                LoadDropdown();
                AssetList = _context.AssetTypes
                    .Include(x => x.Location)
                    .ToList();
                return Page();
            }

            if (DocumentFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(DocumentFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "uploads/docs", fileName);// saving folder

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    DocumentFile.CopyTo(stream);
                }

                Asset.DocumentPath = "/uploads/docs/" + fileName; // saving in database
            }


            if (Asset.Id == 0)
            {
                _context.AssetTypes.Add(Asset);

                TempData["Success"] = "Asset Added Successfully!";
            }
            else
            {
                _context.AssetTypes.Update(Asset);

                TempData["Success"] = "Asset Updated Successfully!";
            }

            _context.SaveChanges();

            return RedirectToPage();

        }

        public void LoadDropdown()
        {
            Locations = _context.Locations
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.LocationName
                }).ToList();
        }
    }

}

