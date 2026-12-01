
namespace TowerApi.Models.BuildingElevators
{
    public class BuildingElevatorQueryRequest
    {
        public long BuildingId { get; set; }
        public string? Search { get; set; }
        public int? ElevatorType { get; set; }
        public bool? IsService { get; set; }
        public bool? IsEmergency { get; set; }
        public bool? IsActive { get; set; }
        public bool IncludeDeleted { get; set; } = false;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class BuildingElevatorInsertRequest
    {
        public long BuildingId { get; set; }
        public string ElevatorCode { get; set; } = string.Empty;
        public string ElevatorName { get; set; } = string.Empty;
        public string? ElevatorNameEn { get; set; }
        public int ElevatorType { get; set; } = 1;
        public int? Capacity { get; set; }
        public decimal? MaxWeight { get; set; }
        public bool IsService { get; set; } = false;
        public bool IsEmergency { get; set; } = false;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class BuildingElevatorUpdateRequest
    {
        public long BuildingId { get; set; }
        public string ElevatorCode { get; set; } = string.Empty;
        public string ElevatorName { get; set; } = string.Empty;
        public string? ElevatorNameEn { get; set; }
        public int ElevatorType { get; set; } = 1;
        public int? Capacity { get; set; }
        public decimal? MaxWeight { get; set; }
        public bool IsService { get; set; } = false;
        public bool IsEmergency { get; set; } = false;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class BuildingElevatorActiveRequest
    {
        public long BuildingId { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingElevatorDeleteRequest
    {
        public long BuildingId { get; set; }
    }

    public class BuildingElevatorBulkSaveItem
    {
        // برای رکورد جدید صفر و برای ویرایش شناسه موجود ارسال شود.
        public long? BuildingElevatorId { get; set; }
        public long BuildingId { get; set; }
        public string ElevatorCode { get; set; } = string.Empty;
        public string ElevatorName { get; set; } = string.Empty;
        public string? ElevatorNameEn { get; set; }
        public int ElevatorType { get; set; } = 1;
        public int? Capacity { get; set; }
        public decimal? MaxWeight { get; set; }
        public bool IsService { get; set; }
        public bool IsEmergency { get; set; }
        public string? Description { get; set; }
        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class BuildingElevatorBulkSaveRequest
    {
        public List<BuildingElevatorBulkSaveItem> Items { get; set; } = new();
    }
}
