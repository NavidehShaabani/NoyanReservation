namespace TowerApi.Models.BuildingParkings
{
    public class BuildingParkingGetRequest
    {
        public long? BuildingId { get; set; }
        public bool? IsActive { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }

    public class BuildingParkingInsertRequest
    {
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string ParkingNumber { get; set; } = string.Empty;
        public string? ParkingDescription { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class BuildingParkingUpdateRequest
    {
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string ParkingNumber { get; set; } = string.Empty;
        public string? ParkingDescription { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingParkingBulkSaveRequest
    {
        public List<BuildingParkingBulkSaveItem> Items { get; set; } = new();
    }

    public class BuildingParkingBulkSaveItem
    {
        public long BuildingParkingId { get; set; }
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string ParkingNumber { get; set; } = string.Empty;
        public string? ParkingDescription { get; set; }
        public bool IsActive { get; set; }
    }
}