using TowerApi.Models.UnitParking;

namespace TowerApi.Repositories.UnitParking
{
    public interface IUnitParkingRepository
    {
        Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            UnitParkingGetRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(long id);

        Task<(int ResultCode, List<dynamic> Data)> GetByUnitIdAsync(
            long unitId,
            UnitParkingGetByUnitIdRequest request);

        Task<(int ResultCode, object? Data)> InsertAsync(
            UnitParkingInsertRequest request,
            int currentUserId);

        Task<(int ResultCode, object? Data)> UpdateAsync(
            long id,
            UnitParkingUpdateRequest request,
            int currentUserId);

        Task<int> BulkSaveAsync(
            UnitParkingBulkSaveRequest request,
            int currentUserId);

        Task<int> DeleteAsync(long id, int currentUserId);
    }
}