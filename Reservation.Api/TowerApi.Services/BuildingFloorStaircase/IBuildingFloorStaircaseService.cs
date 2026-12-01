using TowerApi.Models.BuildingFloorStaircase;

namespace TowerApi.Services.BuildingFloorStaircase
{
    public interface IBuildingFloorStaircaseService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingFloorStaircaseQueryRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingFloorStaircaseId);

        Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingFloorStaircaseInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingFloorStaircaseId,
            BuildingFloorStaircaseUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingFloorStaircaseBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingFloorStaircaseId,
            bool isActive);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingFloorStaircaseId);
    }
}
