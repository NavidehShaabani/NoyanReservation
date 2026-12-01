using TowerApi.Models.BuildingElevators;

namespace TowerApi.Services.BuildingElevators
{
    public interface IBuildingElevatorService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingElevatorQueryRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingElevatorId, long buildingId);

        Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingElevatorInsertRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingElevatorId,
            BuildingElevatorUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingElevatorBulkSaveRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingElevatorId,
            long buildingId,
            bool isActive,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingElevatorId,
            long buildingId,
            long currentUserId);
    }
}
