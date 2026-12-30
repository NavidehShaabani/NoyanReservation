using TowerApi.Models.UnitStorage;

namespace TowerApi.Services.UnitStorage
{
    public interface IUnitStorageService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            UnitStorageGetRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByUnitIdAsync(
            long unitId,
            UnitStorageGetByUnitIdRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            UnitStorageInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey, object? Data)> UpdateAsync(
            long id,
            UnitStorageUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            UnitStorageBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long id,
            long currentUserId);
    }
}