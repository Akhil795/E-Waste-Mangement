using E_Waste_Management.Data;
using E_Waste_Management.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace E_Waste_Management.Pages.Admin
{
    public class IssueAssetsListModel : PageModel
    {
        private readonly AppDbContext _context;

        public IssueAssetsListModel(AppDbContext context)
        {
            _context = context;
        }

        public List<IssueAssetListViewModel> IssueAssets { get; set; }
            = new List<IssueAssetListViewModel>();


        public void OnGet()
        {
            // Get all issued asset details
            var issueDetails = _context.IssueDetails
                .Include(x => x.IssueMaster)
                .Where(x => x.Status == "Issued")
                .OrderByDescending(x => x.IssueMaster!.IssueDate)
                .ToList();


            // Get employee IDs
            var employeeIds = issueDetails
                .Where(x => x.IssueMaster != null &&
                            x.IssueMaster.EmployeeId.HasValue)
                .Select(x => x.IssueMaster!.EmployeeId!.Value)
                .Distinct()
                .ToList();


            // Load employee information
            var employees = _context.Employees
                .Include(x => x.Location)
                .Include(x => x.SubLocation)
                .Where(x => employeeIds.Contains(x.Id))
                .ToList()
                .ToDictionary(x => x.Id);


            // Create list for display
            foreach (var detail in issueDetails)
            {
                var master = detail.IssueMaster;

                if (master == null)
                    continue;


                employees.TryGetValue(
                    master.EmployeeId ?? 0,
                    out var employee);


                IssueAssets.Add(new IssueAssetListViewModel
                {
                    IssueDetailId = detail.Id,

                    IssueMasterId = master.Id,

                    IssueDate = master.IssueDate,

                    IssuedTo = master.IssuedTo,

                    CPFNo = employee?.CPFNo,

                    Name = employee?.Name,

                    Designation = employee?.Designation,

                    Department = employee?.Department,

                    Location = employee?.Location?.LocationName,

                    SubLocation = employee?.SubLocation?.SubLocationName,

                    AssetType = detail.AssetType,

                    Make = detail.MakeName,

                    Model = detail.ModelName,

                    SerialNo = detail.SerialNo,

                    SapAssetId = detail.SapAssetId,

                    BarcodeId = detail.BarcodeId,

                    Remarks = detail.Remarks,

                    RequisitionFile = master.RequisitionFile
                });
            }
        }


        // ==========================================
        // VIEW MODEL
        // ==========================================

        public class IssueAssetListViewModel
        {
            public int IssueDetailId { get; set; }

            public int IssueMasterId { get; set; }

            public DateTime IssueDate { get; set; }

            public string? IssuedTo { get; set; }

            public string? CPFNo { get; set; }

            public string? HODCPFNo { get; set; }

            public string? Name { get; set; }

            public string? Designation { get; set; }

            public string? Department { get; set; }

            public string? Location { get; set; }

            public string? SubLocation { get; set; }

            public string? AssetType { get; set; }

            public string? Make { get; set; }

            public string? Model { get; set; }

            public string? SerialNo { get; set; }

            public string? SapAssetId { get; set; }

            public string? BarcodeId { get; set; }

            public string? Remarks { get; set; }

            public string? RequisitionFile { get; set; }
        }
    }
}