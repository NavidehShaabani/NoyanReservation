
using TowerApi.Models.Unit;

namespace TowerApi.Services.Unit
{
    public interface IUnitService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            UnitQueryRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long unitId);

        Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            UnitInsertRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey, object? Data)> UpdateAsync(
            long unitId, UnitUpdateRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey, object? Data)> BulkSaveAsync(
            UnitBulkSaveRequest request, long currentUserId);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long unitId, bool isActive, long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long unitId, long currentUserId);
    }
}
