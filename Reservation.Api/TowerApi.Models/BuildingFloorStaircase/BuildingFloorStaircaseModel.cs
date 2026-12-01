
namespace TowerApi.Models.BuildingFloorStaircase
{
    public class BuildingFloorStaircaseQueryRequest
    {
        public long? BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public long? BuildingStaircaseId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class BuildingFloorStaircaseInsertRequest
    {
        public long BuildingId { get; set; }
        public long BuildingFloorId { get; set; }
        public long BuildingStaircaseId { get; set; }
    }

    public class BuildingFloorStaircaseUpdateRequest
    {
        public long BuildingFloorId { get; set; }
        public long BuildingStaircaseId { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingFloorStaircaseActiveRequest
    {
        public bool IsActive { get; set; }
    }

    public class BuildingFloorStaircaseBulkSaveRequest
    {
        public List<BuildingFloorStaircaseBulkSaveItem> Items { get; set; } = new();
    }

    public class BuildingFloorStaircaseBulkSaveItem
    {
        public long BuildingFloorStaircaseId { get; set; }
        public long BuildingId { get; set; }
        public long BuildingFloorId { get; set; }
        public long BuildingStaircaseId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
