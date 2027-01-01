using TowerApi.Models.BuildingStorages;

namespace TowerApi.Repositories.BuildingStorages
{
    public interface IBuildingStorageRepository
    {
        Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            BuildingStorageGetRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(long id);

        Task<(int ResultCode, object? Data)> InsertAsync(
            BuildingStorageInsertRequest request,
            int currentUserId);

        Task<(int ResultCode, object? Data)> UpdateAsync(
            long id,
            BuildingStorageUpdateRequest request,
            int currentUserId);

        Task<int> BulkSaveAsync(
            BuildingStorageBulkSaveRequest request,
            int currentUserId);

        Task<int> DeleteAsync(long buildingid, int currentUserId);
        
        Task<(int ResultCode, int DeletedCount)> DeleteByFloorAsync(
            long buildingFloorId,
            int currentUserId);

        Task<int> DeleteByIdAsync(
            long buildingStorageId,
            int currentUserId);
    }
}