
using TowerApi.Models.BuildingStaircase;

namespace TowerApi.Repositories.BuildingStaircase
{
    public interface IBuildingStaircaseRepository
    {
        Task<(int ResultCode, object? Data)> GetAsync(BuildingStaircaseQueryRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(long buildingStaircaseId);

        Task<int> InsertAsync(BuildingStaircaseInsertRequest request, int userId);

        Task<int> UpdateAsync(long buildingStaircaseId, BuildingStaircaseUpdateRequest request, int userId);

        Task<int> BulkSaveAsync(BuildingStaircaseBulkSaveRequest request, int userId);

        Task<int> SetActiveAsync(long buildingStaircaseId, bool isActive, int userId);

        Task<int> DeleteAsync(long buildingStaircaseId, int userId);
    }
}
