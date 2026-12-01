using TowerApi.Models.UnitStaircase;

namespace TowerApi.Repositories.UnitStaircase
{
    public interface IUnitStaircaseRepository
    {
        Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            UnitStaircaseGetRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(
            long unitStaircaseId);

        Task<int> InsertAsync(
            long unitId,
            long buildingStaircaseId,
            bool isPrimary,
            int? userId);

        Task<int> UpdateAsync(
            long unitStaircaseId,
            bool isPrimary,
            bool isActive,
            int? userId);

        Task<int> BulkSaveAsync(
            UnitStaircaseBulkSaveRequest request,
            int? userId);

        Task<int> SetActiveAsync(
            long unitStaircaseId,
            bool isActive);

        Task<int> DeleteAsync(long unitStaircaseId);
    }
}
