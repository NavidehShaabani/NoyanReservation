using TowerApi.Models.BuildingParkings;

namespace TowerApi.Repositories.BuildingParkings
{
    public interface IBuildingParkingRepository
    {
        Task<(int ResultCode, object? Data)> GetAsync(
            BuildingParkingGetRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingParkingId);

        Task<(int ResultCode, object? Data)> InsertAsync(
            BuildingParkingInsertRequest request,
            int userId);

        Task<(int ResultCode, object? Data)> UpdateAsync(
            long buildingParkingId,
            BuildingParkingUpdateRequest request,
            int userId);

        Task<int> BulkSaveAsync(
            BuildingParkingBulkSaveRequest request,
            int userId);

        Task<int> DeleteAsync(
            long buildingId,
            int userId);
        Task<(int ResultCode, int DeletedCount)> DeleteByFloorAsync(
        long buildingFloorId,
        int currentUserId);

        Task<int> DeleteByIdAsync(
            long buildingParkingId,
            int currentUserId);
    }
}