namespace TowerApi.Models.BuildingConfigurations
{
    public class BuildingConfigurationCreateRequest
    {
        public long BuildingId { get; set; }

        public int BasementFloorCount { get; set; } = 0;

        public int GroundFloorCount { get; set; } = 1;

        public int AboveGroundFloorCount { get; set; } = 0;

        public int StaircaseCount { get; set; } = 1;

        public int ElevatorCount { get; set; } = 0;

        public int DefaultUnitsPerFloor { get; set; } = 1;

        public int FloorNamingType { get; set; } = 1501;

        public int FloorNumberStart { get; set; } = 1;

        public int UnitNamingType { get; set; } = 1401;

        public int UnitNumberPattern { get; set; } = 1701;

        public string? UnitLetterStart { get; set; }

        public string? UnitLetterEnd { get; set; }

        public bool IsUnitNumberUnique { get; set; } = true;

        public bool ResetUnitNumberPerFloor { get; set; } = true;

        public bool AllowExceedFloorCapacity { get; set; } = false;
    }

    public class BuildingConfigurationUpdateRequest
    {
        public int BasementFloorCount { get; set; }

        public int GroundFloorCount { get; set; }

        public int AboveGroundFloorCount { get; set; }

        public int StaircaseCount { get; set; }

        public int ElevatorCount { get; set; }

        public int DefaultUnitsPerFloor { get; set; }

        public int FloorNamingType { get; set; }

        public int FloorNumberStart { get; set; }

        public int UnitNamingType { get; set; }

        public int UnitNumberPattern { get; set; }

        public string? UnitLetterStart { get; set; }

        public string? UnitLetterEnd { get; set; }

        public bool IsUnitNumberUnique { get; set; }

        public bool ResetUnitNumberPerFloor { get; set; }

        public bool AllowExceedFloorCapacity { get; set; }
    }

    public class BuildingConfigurationQueryRequest
    {
        public long? BuildingId { get; set; }

        public bool? IsActive { get; set; }
    }

    public class BuildingConfigurationViewModel
    {
        public long BuildingConfigurationId { get; set; }

        public long BuildingId { get; set; }

        public int BasementFloorCount { get; set; }

        public int GroundFloorCount { get; set; }

        public int AboveGroundFloorCount { get; set; }

        public int StaircaseCount { get; set; }

        public int ElevatorCount { get; set; }

        public int DefaultUnitsPerFloor { get; set; }

        public int FloorNamingType { get; set; }

        public int FloorNumberStart { get; set; }

        public int UnitNamingType { get; set; }

        public int UnitNumberPattern { get; set; }

        public string? UnitLetterStart { get; set; }

        public string? UnitLetterEnd { get; set; }

        public bool IsUnitNumberUnique { get; set; }

        public bool ResetUnitNumberPerFloor { get; set; }

        public bool AllowExceedFloorCapacity { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? UserCreater { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UserUpdater { get; set; }
    }

    public class BuildingConfigurationBulkItem
    {
        public long? BuildingConfigurationId { get; set; }

        public long BuildingId { get; set; }

        public int BasementFloorCount { get; set; }

        public int GroundFloorCount { get; set; }

        public int AboveGroundFloorCount { get; set; }

        public int StaircaseCount { get; set; }

        public int ElevatorCount { get; set; }

        public int DefaultUnitsPerFloor { get; set; }

        public int FloorNamingType { get; set; }

        public int FloorNumberStart { get; set; }

        public int UnitNamingType { get; set; }

        public int UnitNumberPattern { get; set; }

        public string? UnitLetterStart { get; set; }

        public string? UnitLetterEnd { get; set; }

        public bool IsUnitNumberUnique { get; set; } = true;

        public bool ResetUnitNumberPerFloor { get; set; } = true;

        public bool AllowExceedFloorCapacity { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class BuildingConfigurationBulkSaveRequest
    {
        public List<BuildingConfigurationBulkItem> Items { get; set; } = new();
    }
}