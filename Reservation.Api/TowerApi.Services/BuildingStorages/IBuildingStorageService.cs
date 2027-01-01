using TowerApi.Models.BuildingStorages;

namespace TowerApi.Services.BuildingStorages
{
    public interface IBuildingStorageService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingStorageGetRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id);

        Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            BuildingStorageInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey, object? Data)> UpdateAsync(
            long id,
            BuildingStorageUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingStorageBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingid,
            long currentUserId);
        Task<(int ResultCode, string MessageKey, object? Data)> DeleteByFloorAsync(
            long buildingFloorId,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteByIdAsync(
            long buildingStorageId,
            long currentUserId);
    }
}