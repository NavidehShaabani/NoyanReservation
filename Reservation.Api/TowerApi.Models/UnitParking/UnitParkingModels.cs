namespace TowerApi.Models.UnitParking
{
    public class UnitParkingGetRequest
    {
        public long? UnitId { get; set; }
        public long? BuildingParkingId { get; set; }
        public int? AllocationType { get; set; }
        public bool? IsActive { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }

    public class UnitParkingGetByUnitIdRequest
    {
        public bool? OnlyActive { get; set; }
        public bool IncludeDeleted { get; set; } = false;
    }

    public class UnitParkingInsertRequest
    {
        public long UnitId { get; set; }
        public long BuildingParkingId { get; set; }
        public int AllocationType { get; set; }
        public int? RentalSource { get; set; }
        public long? RentalUnitId { get; set; }
        public string? AllocationDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UnitParkingUpdateRequest
    {
        public long UnitId { get; set; }
        public long BuildingParkingId { get; set; }
        public int AllocationType { get; set; }
        public int? RentalSource { get; set; }
        public long? RentalUnitId { get; set; }
        public string? AllocationDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class UnitParkingBulkSaveRequest
    {
        public List<UnitParkingBulkSaveItem> Items { get; set; } = new();
    }

    public class UnitParkingBulkSaveItem
    {
        public long UnitParkingId { get; set; }
        public long UnitId { get; set; }
        public long BuildingParkingId { get; set; }
        public int AllocationType { get; set; }
        public int? RentalSource { get; set; }
        public long? RentalUnitId { get; set; }
        public string? AllocationDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}