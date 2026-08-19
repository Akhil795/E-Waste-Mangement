namespace E_Waste_Management.Models
{
    public class AssetTypeLocation
    {
        public int Id { get; set; }

        public int AssetTypeId { get; set; }
        public AssetType AssetType { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }
    }
}
