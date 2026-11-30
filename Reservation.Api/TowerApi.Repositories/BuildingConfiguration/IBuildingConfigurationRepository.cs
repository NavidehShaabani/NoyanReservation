using TowerApi.Models.BuildingConfigurations;

namespace TowerApi.Repositories.BuildingConfigurations
{
    public interface IBuildingConfigurationRepository
    {
        Task<(int ResultCode, BuildingConfigurationViewModel? Data)> AddAsync(
            BuildingConfigurationCreateRequest request,
            int userId);

        Task<int> EditAsync(
            long id,
            BuildingConfigurationUpdateRequest request,
            int userId);

        Task<int> DeleteAsync(
            long id,
            int userId);

        Task<(int ResultCode, BuildingConfigurationViewModel? Data)> GetByIdAsync(
            long id);

        Task<(int ResultCode, List<BuildingConfigurationViewModel> Data)> GetListAsync(
            BuildingConfigurationQueryRequest request);

        Task<int> BulkSaveAsync(
            IEnumerable<BuildingConfigurationBulkItem> items,
            int userId);
    }
}