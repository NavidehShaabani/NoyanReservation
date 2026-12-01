using TowerApi.Models.BuildingStaircaseElevators;

namespace TowerApi.Services.BuildingStaircaseElevators
{
    public interface IBuildingStaircaseElevatorService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingStaircaseElevatorGetRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingStaircaseElevatorId,
            long buildingId);

        Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingStaircaseElevatorInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingStaircaseElevatorId,
            BuildingStaircaseElevatorUpdateRequest request);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingStaircaseElevatorBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingStaircaseElevatorId,
            long buildingId,
            bool isActive);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingStaircaseElevatorId,
            long buildingId);
    }
}
