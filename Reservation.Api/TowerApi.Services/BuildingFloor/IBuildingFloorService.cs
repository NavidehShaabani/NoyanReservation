
using TowerApi.Models.BuildingFloor;

namespace TowerApi.Services.BuildingFloor
{
    public interface IBuildingFloorService
    {
        Task<(int ResultCode, string MessageKey)> AddAsync(
            BuildingFloorCreateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> EditAsync(
            long id,
            BuildingFloorUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(long id);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id);

        Task<(int ResultCode, string MessageKey, object? Data)> GetListAsync(
            BuildingFloorQueryRequest request);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long id,
            BuildingFloorActiveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingFloorBulkSaveRequest request,
            long currentUserId);
        Task<(int ResultCode, string MessageKey)> DeleteByBuildingIdAsync(
            long buildingId,
            bool isAcceptor);
    }
}
