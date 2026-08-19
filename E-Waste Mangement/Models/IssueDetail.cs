using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class IssueDetail
    {
        public int Id { get; set; }

        public int IssueMasterId { get; set; }

        public int AssetId { get; set; }

        public string? AssetType { get; set; }

        public string? MakeName { get; set; }

        public string? ModelName { get; set; }

        public string? SerialNo { get; set; }

        public string? SapAssetId { get; set; }

        public string? BarcodeId { get; set; }

        public string? Remarks { get; set; }

        public string? Status { get; set; }
        public string? Availability { get; set; }

        public IssueMaster? IssueMaster { get; set; }

        ////[Required]
        //public string? Make { get; set; }

        ////[Required]
        //public string? Model { get; set; }
    }
}
