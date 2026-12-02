using TowerApi.Models.BuildingFloorElevator;

namespace TowerApi.Repositories.BuildingFloorElevator
{
    public interface IBuildingFloorElevatorRepository
    {
        Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            BuildingFloorElevatorGetRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingFloorElevatorId,
            long buildingId);

        Task<int> InsertAsync(
            BuildingFloorElevatorInsertRequest request,
            int userId);

        Task<int> UpdateAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorUpdateRequest request);

        Task<int> BulkSaveAsync(
            BuildingFloorElevatorBulkSaveRequest request,
            int currentUserId);

        Task<int> SetActiveAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorSetActiveRequest request);

        Task<int> DeleteAsync(
            long buildingFloorElevatorId,
            long buildingId);
    }
}
