using TowerApi.Models.BuildingParkings;

namespace TowerApi.Services.BuildingParkings
{
    public interface IBuildingParkingService
    {
        Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingParkingGetRequest request);

        Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingParkingId);

        Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            BuildingParkingInsertRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey, object? Data)> UpdateAsync(
            long buildingParkingId,
            BuildingParkingUpdateRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingParkingBulkSaveRequest request,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingId,
            long currentUserId);
        Task<(int ResultCode, string MessageKey, object? Data)> DeleteByFloorAsync(
            long buildingFloorId,
            long currentUserId);

        Task<(int ResultCode, string MessageKey)> DeleteByIdAsync(
            long buildingParkingId,
            long currentUserId);
    }
}