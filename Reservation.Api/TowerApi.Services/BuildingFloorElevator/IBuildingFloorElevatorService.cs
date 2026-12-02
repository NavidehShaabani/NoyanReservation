using TowerApi.Models.BuildingFloorElevator;

namespace TowerApi.Services.BuildingFloorElevator
{
    public interface IBuildingFloorElevatorService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingFloorElevatorGetRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingFloorElevatorId,
            long buildingId);

        Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingFloorElevatorInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorUpdateRequest request);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingFloorElevatorBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorSetActiveRequest request);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingFloorElevatorId,
            long buildingId);
    }
}
