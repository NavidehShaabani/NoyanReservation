using TowerApi.Models.BuildingConfigurations;

namespace TowerApi.Services.BuildingConfigurations
{
    public interface IBuildingConfigurationService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> AddAsync(
            BuildingConfigurationCreateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> EditAsync(
            long id,
            BuildingConfigurationUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long id,
            long currentUserId);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id);

        Task<(int ResultCode, string MessageKey, object? Data)> GetListAsync(
            BuildingConfigurationQueryRequest request);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingConfigurationBulkSaveRequest request,
            long currentUserId);
    }
}