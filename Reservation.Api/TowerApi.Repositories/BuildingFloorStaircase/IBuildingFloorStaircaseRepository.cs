using TowerApi.Models.BuildingFloorStaircase;

namespace TowerApi.Repositories.BuildingFloorStaircase
{
    public interface IBuildingFloorStaircaseRepository
    {
        Task<(int ResultCode, object? Data)> GetAsync(
            BuildingFloorStaircaseQueryRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingFloorStaircaseId);

        Task<int> InsertAsync(
            BuildingFloorStaircaseInsertRequest request,
            int userId);

        Task<int> UpdateAsync(
            long buildingFloorStaircaseId,
            BuildingFloorStaircaseUpdateRequest request,
            int userId);

        Task<int> BulkSaveAsync(
            BuildingFloorStaircaseBulkSaveRequest request,
            int userId);

        Task<int> SetActiveAsync(
            long buildingFloorStaircaseId,
            bool isActive);

        Task<int> DeleteAsync(long buildingFloorStaircaseId);
    }
}
