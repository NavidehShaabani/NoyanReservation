using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerApi.Models.BuildingFloorElevator
{
    public class BuildingFloorElevatorGetRequest
    {
        public long BuildingId { get; set; }
        public long? BuildingFloorId { get; set; }
        public long? BuildingElevatorId { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class BuildingFloorElevatorInsertRequest
    {
        public long BuildingId { get; set; }
        public long BuildingFloorId { get; set; }
        public long BuildingElevatorId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class BuildingFloorElevatorUpdateRequest
    {
        public long BuildingId { get; set; }
        public long BuildingFloorId { get; set; }
        public long BuildingElevatorId { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingFloorElevatorSetActiveRequest
    {
        public long BuildingId { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingFloorElevatorBulkSaveRequest
    {
        public List<BuildingFloorElevatorBulkSaveItem> Items { get; set; } = new();
    }

    public class BuildingFloorElevatorBulkSaveItem
    {
        public long? BuildingFloorElevatorId { get; set; }
        public long BuildingId { get; set; }
        public long BuildingFloorId { get; set; }
        public long BuildingElevatorId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

