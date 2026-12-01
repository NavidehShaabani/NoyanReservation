using TowerApi.Models.BuildingElevators;

namespace TowerApi.Repositories.BuildingElevators
{
    public interface IBuildingElevatorRepository
    {
        Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            BuildingElevatorQueryRequest request);

        Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingElevatorId, long buildingId);

        Task<int> InsertAsync(
            BuildingElevatorInsertRequest request, int userId);

        Task<int> UpdateAsync(
            long buildingElevatorId,
            BuildingElevatorUpdateRequest request,
            int userId);

        Task<int> BulkSaveAsync(
            BuildingElevatorBulkSaveRequest request, int userId);

        Task<int> SetActiveAsync(
            long buildingElevatorId, long buildingId,
            bool isActive, int userId);

        Task<int> DeleteAsync(
            long buildingElevatorId, long buildingId, int userId);
    }
}
