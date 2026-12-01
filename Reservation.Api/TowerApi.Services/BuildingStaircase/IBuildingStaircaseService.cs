
using TowerApi.Models.BuildingStaircase;

namespace TowerApi.Services.BuildingStaircase
{
    public interface IBuildingStaircaseService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingStaircaseQueryRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingStaircaseId);

        Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingStaircaseInsertRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingStaircaseId, BuildingStaircaseUpdateRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingStaircaseBulkSaveRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingStaircaseId, bool isActive, long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingStaircaseId, long currentUserId);
    }
}
