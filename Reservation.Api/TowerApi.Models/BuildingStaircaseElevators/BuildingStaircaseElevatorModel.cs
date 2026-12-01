using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerApi.Models.BuildingStaircaseElevators
{
    public class BuildingStaircaseElevatorGetRequest
    {
        public long BuildingId { get; set; }
        public long? BuildingStaircaseId { get; set; }
        public long? BuildingElevatorId { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class BuildingStaircaseElevatorInsertRequest
    {
        public long BuildingId { get; set; }
        public long BuildingStaircaseId { get; set; }
        public long BuildingElevatorId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class BuildingStaircaseElevatorUpdateRequest
    {
        public long BuildingId { get; set; }
        public long BuildingStaircaseId { get; set; }
        public long BuildingElevatorId { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingStaircaseElevatorActiveRequest
    {
        public long BuildingId { get; set; }
        public bool IsActive { get; set; }
    }

    public class BuildingStaircaseElevatorDeleteRequest
    {
        public long BuildingId { get; set; }
    }

    public class BuildingStaircaseElevatorBulkSaveRequest
    {
        public List<BuildingStaircaseElevatorBulkSaveItem> Items { get; set; } = new();
    }

    public class BuildingStaircaseElevatorBulkSaveItem
    {
        public long? BuildingStaircaseElevatorId { get; set; }
        public long BuildingId { get; set; }
        public long BuildingStaircaseId { get; set; }
        public long BuildingElevatorId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
