
namespace TowerApi.Models.UnitStaircase
{
    public class UnitStaircaseGetRequest
    {
        public long? UnitId { get; set; }
        public long? BuildingFloorId { get; set; }
        public long? BuildingStaircaseId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class UnitStaircaseInsertRequest
    {
        public long UnitId { get; set; }
        public long BuildingStaircaseId { get; set; }
        public bool IsPrimary { get; set; } = false;
    }

    public class UnitStaircaseUpdateRequest
    {
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
    }

    public class UnitStaircaseSetActiveRequest
    {
        public bool IsActive { get; set; }
    }

    public class UnitStaircaseBulkSaveRequest
    {
        public List<UnitStaircaseBulkSaveItem> Items { get; set; } = new();
    }

    public class UnitStaircaseBulkSaveItem
    {
        public long UnitStaircaseId { get; set; }
        public long UnitId { get; set; }
        public long BuildingFloorId { get; set; }
        public long BuildingStaircaseId { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
    }
}
