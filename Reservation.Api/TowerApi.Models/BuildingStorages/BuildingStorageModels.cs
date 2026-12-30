namespace TowerApi.Models.BuildingStorages
{
    public class BuildingStorageGetRequest
    {
        public long? BuildingId { get; set; }
        public bool? IsActive { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }

    public class BuildingStorageInsertRequest
    {
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string StorageNumber { get; set; } = string.Empty;
        public decimal? StorageArea { get; set; }
        public string? StorageDescription { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class BuildingStorageUpdateRequest
    {
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string StorageNumber { get; set; } = string.Empty;
        public decimal? StorageArea { get; set; }
        public string? StorageDescription { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingStorageBulkSaveRequest
    {
        public List<BuildingStorageBulkSaveItem> Items { get; set; } = new();
    }

    public class BuildingStorageBulkSaveItem
    {
        public long BuildingStorageId { get; set; }
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string StorageNumber { get; set; } = string.Empty;
        public decimal? StorageArea { get; set; }
        public string? StorageDescription { get; set; }
        public bool IsActive { get; set; }
    }
}