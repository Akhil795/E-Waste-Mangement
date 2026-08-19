using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class AssetType
    {
        public int Id { get; set; }

        [Required]
        public string? AssetName { get; set; }

        //public string? AssetOtherInfo { get; set; }

        // Asset Image
        public string? ImagePath { get; set; }

        // Asset Other Information
        public string? AssetOtherInfo { get; set; }

        [Required]
        public string? Make { get; set; }

        [Required]
        public string? Model { get; set; }

        public string? Specification { get; set; }

        [Required]
        public string? WarrantyStatus { get; set; }

        //public DateTime? WarrantyStartDate { get; set; }
        //public DateTime? WarrantyEndDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? WarrantyStartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? WarrantyEndDate { get; set; }
        public string? VendorName { get; set; }
       
        public string? VendorAddress { get; set; }
        public string? VendorEmail { get; set; }

        [Required]
        [RegularExpression(@"^\d{10,12}$", ErrorMessage = "Contact must be 10 to 12 digits only")]
        public string? VendorContact { get; set; }

        public string? Purchased { get; set; }
        public decimal? UnitPrice { get; set; }
        //public decimal? UnitPrice { get; set; } = null;
        //[DisplayFormat(ConvertEmptyStringToNull = true)]
        //public decimal? UnitPrice { get; set; }

        public string? ProductiveLife { get; set; }

        public string? DocumentPath { get; set; }
        //public string? ImagePath { get; set; }

        public string? Remarks { get; set; }

        public int? LocationId { get; set; }
        public Location? Location { get; set; }
    }
}