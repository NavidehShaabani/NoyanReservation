using TowerApi.Models.UnitStaircase;

namespace TowerApi.Services.UnitStaircase
{
    public interface IUnitStaircaseService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            UnitStaircaseGetRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long unitStaircaseId);

        Task<(int ResultCode, string MessageKey)> InsertAsync(
            UnitStaircaseInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long unitStaircaseId,
            UnitStaircaseUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            UnitStaircaseBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long unitStaircaseId,
            UnitStaircaseSetActiveRequest request);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long unitStaircaseId);
    }
}
