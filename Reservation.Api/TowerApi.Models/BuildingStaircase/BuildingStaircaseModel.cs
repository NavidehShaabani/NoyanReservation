
namespace TowerApi.Models.BuildingStaircase
{
    public class BuildingStaircaseQueryRequest
    {
        public long? BuildingId { get; set; }
        public bool? IsActive { get; set; }
        public int? StaircaseType { get; set; } = 1301;
    }

    public class BuildingStaircaseInsertRequest
    {
        public long BuildingId { get; set; }
        public string StaircaseCode { get; set; } = string.Empty;
        public string StaircaseName { get; set; } = string.Empty;
        public string? StaircaseNameEn { get; set; }
        public int StaircaseType { get; set; } = 1301;
        public bool IsEmergency { get; set; }
        public string? Description { get; set; }
        public int DisplayOrder { get; set; } = 1;
    }

    public class BuildingStaircaseUpdateRequest
    {
        public string StaircaseCode { get; set; } = string.Empty;
        public string StaircaseName { get; set; } = string.Empty;
        public string? StaircaseNameEn { get; set; }
        public int StaircaseType { get; set; } = 1301;
        public bool IsEmergency { get; set; }
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class BuildingStaircaseActiveRequest
    {
        public bool IsActive { get; set; }
    }

    public class BuildingStaircaseBulkSaveRequest
    {
        public List<BuildingStaircaseBulkSaveItem> Items { get; set; } = new();
    }

    public class BuildingStaircaseBulkSaveItem
    {
        public long BuildingStaircaseId { get; set; }
        public long BuildingId { get; set; }
        public string StaircaseCode { get; set; } = string.Empty;
        public string StaircaseName { get; set; } = string.Empty;
        public string? StaircaseNameEn { get; set; }
        public int StaircaseType { get; set; } = 1301;
        public bool IsEmergency { get; set; }
        public string? Description { get; set; }
        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
