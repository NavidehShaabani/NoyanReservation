
namespace TowerApi.Models.Unit
{
    public class UnitQueryRequest
    {
        public long? BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public int? FloorNumber { get; set; }
        public bool? IsActive { get; set; }
        public string? UnitNumber { get; set; }
    }

    public class UnitInsertRequest
    {
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string UnitNumber { get; set; } = string.Empty;
        public decimal? Area { get; set; }
        public byte? Bedrooms { get; set; }
        public string? UnitDescription { get; set; }
    }

    public class UnitUpdateRequest
    {
        public long? BuildingFloorId { get; set; }
        public string UnitNumber { get; set; } = string.Empty;
        public decimal? Area { get; set; }
        public byte? Bedrooms { get; set; }
        public string? UnitDescription { get; set; }
    }

    public class UnitSetActiveRequest
    {
        public bool IsActive { get; set; }
    }

    public class UnitBulkSaveItem
    {
        // برای رکورد جدید مقدار صفر ارسال شود.
        public long UnitId { get; set; }

        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public string UnitNumber { get; set; } = string.Empty;
        public decimal? Area { get; set; }
        public byte? Bedrooms { get; set; }
        public string? UnitDescription { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UnitBulkSaveRequest
    {
        public List<UnitBulkSaveItem> Items { get; set; } = new();
    }
}
