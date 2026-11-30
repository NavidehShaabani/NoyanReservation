
using TowerApi.Models.BuildingFloor;

namespace TowerApi.Repositories.BuildingFloor
{
    public interface IBuildingFloorRepository
    {
        Task<(int ResultCode, BuildingFloorViewModel? Data)> AddAsync(
            BuildingFloorCreateRequest request,
            int userId);

        Task<int> EditAsync(
            long id,
            BuildingFloorUpdateRequest request,
            int userId);

        Task<int> DeleteAsync(long id);

        Task<(int ResultCode, BuildingFloorViewModel? Data)> GetByIdAsync(
            long id);

        Task<(int ResultCode, List<BuildingFloorViewModel> Data)> GetListAsync(
            BuildingFloorQueryRequest request);

        Task<int> SetActiveAsync(
            long id,
            bool isActive,
            int userId);

        Task<int> BulkSaveAsync(
            IEnumerable<BuildingFloorBulkItem> items,
            int userId);
    }
}
