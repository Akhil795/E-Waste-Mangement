using System.ComponentModel.DataAnnotations;

namespace E_Waste_Management.Models
{
    public class AssetTransferHistory
    {
        public int Id { get; set; }

        [Required]
        public int AssetId { get; set; }

        public Asset? Asset { get; set; }

        [Required]
        public int FromStoreId { get; set; }

        public Store? FromStore { get; set; }

        [Required]
        public int ToStoreId { get; set; }

        public Store? ToStore { get; set; }

        public DateTime TransferDate { get; set; } = DateTime.Now;

        public string? Remarks { get; set; }
    }
}