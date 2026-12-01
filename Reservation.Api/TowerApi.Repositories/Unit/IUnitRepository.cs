using TowerApi.Models.Unit;

namespace TowerApi.Repositories.Unit
{
    public interface IUnitRepository
    {
        Task<(int ResultCode, List<dynamic> Data)> GetAsync(UnitQueryRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(long unitId);

        Task<(int ResultCode, object? Data)> InsertAsync(
            UnitInsertRequest request, int userId);

        Task<(int ResultCode, object? Data)> UpdateAsync(
            long unitId, UnitUpdateRequest request, int userId);

        Task<(int ResultCode, List<dynamic> Data)> BulkSaveAsync(
            UnitBulkSaveRequest request, int userId);

        Task<int> SetActiveAsync(long unitId, bool isActive, int userId);

        Task<int> DeleteAsync(long unitId, int userId);
    }
}