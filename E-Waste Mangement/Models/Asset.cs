using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
   
    public class Asset
    {
        public int Id { get; set; }

        [Required]
        public int AssetTypeId { get; set; }
        //public string? AssetTypeId { get; set; }


        public string? AssetName { get; set; }

        [ValidateNever]
        public AssetType? AssetType { get; set; }

        [Required]
        public string? Make { get; set; }

        [Required]
        public string? Model { get; set; }

        [Required]
        public int StoreId { get; set; }

        [ValidateNever]
        public Store? Store { get; set; }

        public string? SerialNo { get; set; }

        [Required]
        public string? CompanyCode { get; set; }

        [Required]
        public string? PlantCode { get; set; }

        public string? SapAssetId { get; set; }

        public string? Acquisition { get; set; }
        public string? Remarks { get; set; }

        public string? AssetImage { get; set; }
        public string? SerialImage { get; set; }
        public string? QrImage { get; set; }

        public string? Status { get; set; }// it connect form issueasset

        public string? BarcodeId { get; set; }

        public string? Barcode { get; set; }

        public string? QrCode { get; set; }

        public string? AssetStatus { get; set; }

        public string? Availability { get; set; }
    }
}
