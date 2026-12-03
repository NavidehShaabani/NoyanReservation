
namespace TowerApi.Models.BuildingFloor
{
    public class BuildingFloorCreateRequest
    {
        public long BuildingId { get; set; }

        public int FloorNumber { get; set; }

        public int FloorType { get; set; }

        public string FloorCode { get; set; } = string.Empty;

        public string FloorName { get; set; } = string.Empty;

        public string? FloorNameEn { get; set; }

        public int MaxUnits { get; set; } = 1;
    }

    public class BuildingFloorUpdateRequest
    {
        public int FloorType { get; set; }

        public int FloorNumber { get; set; }

        public string FloorCode { get; set; } = string.Empty;

        public string FloorName { get; set; } = string.Empty;

        public string? FloorNameEn { get; set; }

        public int MaxUnits { get; set; }
    }

    public class BuildingFloorQueryRequest
    {
        public long? BuildingId { get; set; }

        public bool? IsActive { get; set; }
    }

    public class BuildingFloorViewModel
    {
        public long BuildingFloorId { get; set; }

        public long BuildingId { get; set; }

        public int FloorNumber { get; set; }

        public int FloorType { get; set; }

        public string FloorCode { get; set; } = string.Empty;

        public string FloorName { get; set; } = string.Empty;

        public string? FloorNameEn { get; set; }

        public int MaxUnits { get; set; }

        public long UnitCount { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? UserCreater { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UserUpdater { get; set; }
    }

    public class BuildingFloorBulkItem
    {
        public long? BuildingFloorId { get; set; }

        public long BuildingId { get; set; }

        public int FloorNumber { get; set; }

        public int FloorType { get; set; }
        
        public string FloorCode { get; set; } = string.Empty;

        public string FloorName { get; set; } = string.Empty;

        public string? FloorNameEn { get; set; }

        public int MaxUnits { get; set; } = 1;

        public bool IsActive { get; set; } = true;
    }

    public class BuildingFloorBulkSaveRequest
    {
        public List<BuildingFloorBulkItem> Items { get; set; } = new();
    }

    public class BuildingFloorActiveRequest
    {
        public bool IsActive { get; set; }
    }
    public class BuildingFloorsDeleteByBuildingRequest
    {
        public long BuildingId { get; set; }
        public bool IsAcceptor { get; set; } = false;
    }
}
