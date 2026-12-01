using TowerApi.Models.BuildingStaircaseElevators;

namespace TowerApi.Repositories.BuildingStaircaseElevators
{
    public interface IBuildingStaircaseElevatorRepository
    {
        Task<(int ResultCode, object? Data)> GetAsync(
            BuildingStaircaseElevatorGetRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingStaircaseElevatorId,
            long buildingId);

        Task<int> InsertAsync(
            BuildingStaircaseElevatorInsertRequest request,
            int currentUserId);

        Task<int> UpdateAsync(
            long buildingStaircaseElevatorId,
            BuildingStaircaseElevatorUpdateRequest request);

        Task<int> BulkSaveAsync(
            BuildingStaircaseElevatorBulkSaveRequest request,
            int currentUserId);

        Task<int> SetActiveAsync(
            long buildingStaircaseElevatorId,
            long buildingId,
            bool isActive);

        Task<int> DeleteAsync(
            long buildingStaircaseElevatorId,
            long buildingId);
    }
}
