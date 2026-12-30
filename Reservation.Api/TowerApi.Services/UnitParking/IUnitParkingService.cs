using TowerApi.Models.UnitParking;

namespace TowerApi.Services.UnitParking
{
    public interface IUnitParkingService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            UnitParkingGetRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByUnitIdAsync(
            long unitId,
            UnitParkingGetByUnitIdRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            UnitParkingInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey, object? Data)> UpdateAsync(
            long id,
            UnitParkingUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            UnitParkingBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long id,
            long currentUserId);
    }
}