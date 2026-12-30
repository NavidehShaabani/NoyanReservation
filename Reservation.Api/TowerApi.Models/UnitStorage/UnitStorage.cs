namespace TowerApi.Models.UnitStorage
{
    public class UnitStorageGetRequest
    {
        public long? UnitId { get; set; }
        public long? BuildingStorageId { get; set; }
        public int? AllocationType { get; set; }
        public bool? IsActive { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }

    public class UnitStorageGetByUnitIdRequest
    {
        public bool? OnlyActive { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }

    public class UnitStorageInsertRequest
    {
        public long UnitId { get; set; }
        public long BuildingStorageId { get; set; }
        public int AllocationType { get; set; }
        public int? RentalSource { get; set; }
        public long? RentalUnitId { get; set; }
        public string? AllocationDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UnitStorageUpdateRequest
    {
        public long UnitId { get; set; }
        public long BuildingStorageId { get; set; }
        public int AllocationType { get; set; }
        public int? RentalSource { get; set; }
        public long? RentalUnitId { get; set; }
        public string? AllocationDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class UnitStorageBulkSaveRequest
    {
        public List<UnitStorageBulkSaveItem> Items { get; set; } = new();
    }

    public class UnitStorageBulkSaveItem
    {
        public long UnitStorageId { get; set; }
        public long UnitId { get; set; }
        public long BuildingStorageId { get; set; }
        public int AllocationType { get; set; }
        public int? RentalSource { get; set; }
        public long? RentalUnitId { get; set; }
        public string? AllocationDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}