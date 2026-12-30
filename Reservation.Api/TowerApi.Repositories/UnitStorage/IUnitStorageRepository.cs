using TowerApi.Models.UnitStorage;

namespace TowerApi.Repositories.UnitStorage
{
    public interface IUnitStorageRepository
    {
        Task<List<dynamic>> GetAsync(UnitStorageGetRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(long id);

        Task<List<dynamic>> GetByUnitIdAsync(
            long unitId,
            UnitStorageGetByUnitIdRequest request);

        Task<(int ResultCode, object? Data)> InsertAsync(
            UnitStorageInsertRequest request,
            int currentUserId);

        Task<(int ResultCode, object? Data)> UpdateAsync(
            long id,
            UnitStorageUpdateRequest request,
            int currentUserId);

        Task<int> BulkSaveAsync(
            UnitStorageBulkSaveRequest request,
            int currentUserId);

        Task<int> DeleteAsync(long id, int currentUserId);
    }
}