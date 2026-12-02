using TowerApi.Models.BuildingFloorElevator;
using TowerApi.Repositories.BuildingFloorElevator;
using TowerApi.Services.Helper;

namespace TowerApi.Services.BuildingFloorElevator
{
    public class BuildingFloorElevatorService
        : IBuildingFloorElevatorService
    {
        private readonly IBuildingFloorElevatorRepository _repository;

        public BuildingFloorElevatorService(
            IBuildingFloorElevatorRepository repository)
        {
            _repository = repository;
        }

        private static int? ValidateUserId(long currentUserId)
        {
            if (currentUserId <= 0 || currentUserId > int.MaxValue)
                return null;

            return (int)currentUserId;
        }

        private static string GetMessageKey(
            int resultCode,
            string successKey)
        {
            return resultCode switch
            {
                200 => successKey,
                400 => "BuildingFloorElevator.InvalidData",
                404 => "BuildingFloorElevator.NotFound",
                409 => "BuildingFloorElevator.Conflict",
                _ => ApiResponseMessageMapper.GetMessageKey(resultCode)
            };
        }

        public async Task<(
            int ResultCode,
            string MessageKey,
            object? Data)> GetAsync(
                BuildingFloorElevatorGetRequest request)
        {
            var (resultCode, data) = await _repository.GetAsync(request);

            return (
                resultCode,
                GetMessageKey(
                    resultCode,
                    "BuildingFloorElevator.GetSuccessfully"),
                data
            );
        }

        public async Task<(
            int ResultCode,
            string MessageKey,
            object? Data)> GetByIdAsync(
                long buildingFloorElevatorId,
                long buildingId)
        {
            if (buildingFloorElevatorId <= 0 || buildingId <= 0)
            {
                return (
                    400,
                    "BuildingFloorElevator.InvalidData",
                    null
                );
            }

            var (resultCode, data) =
                await _repository.GetByIdAsync(
                    buildingFloorElevatorId,
                    buildingId);

            return (
                resultCode,
                GetMessageKey(
                    resultCode,
                    "BuildingFloorElevator.GetByIdSuccessfully"),
                data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingFloorElevatorInsertRequest request,
            long currentUserId)
        {
            if (request.BuildingId <= 0 ||
                request.BuildingFloorId <= 0 ||
                request.BuildingElevatorId <= 0)
            {
                return (400, "BuildingFloorElevator.InvalidData");
            }

            var userId = ValidateUserId(currentUserId);

            if (userId == null)
            {
                return (400, "BuildingFloorElevator.InvalidUserId");
            }

            var resultCode = await _repository.InsertAsync(
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(
                    resultCode,
                    "BuildingFloorElevator.InsertSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorUpdateRequest request)
        {
            if (buildingFloorElevatorId <= 0 ||
                request.BuildingId <= 0 ||
                request.BuildingFloorId <= 0 ||
                request.BuildingElevatorId <= 0)
            {
                return (400, "BuildingFloorElevator.InvalidData");
            }

            var resultCode = await _repository.UpdateAsync(
                buildingFloorElevatorId,
                request);

            return (
                resultCode,
                GetMessageKey(
                    resultCode,
                    "BuildingFloorElevator.UpdateSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingFloorElevatorBulkSaveRequest request,
            long currentUserId)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return (400, "BuildingFloorElevator.EmptyItems");
            }

            if (request.Items.Any(x =>
                x.BuildingId <= 0 ||
                x.BuildingFloorId <= 0 ||
                x.BuildingElevatorId <= 0 ||
                (x.BuildingFloorElevatorId.HasValue &&
                 x.BuildingFloorElevatorId.Value < 0)))
            {
                return (400, "BuildingFloorElevator.InvalidData");
            }

            var userId = ValidateUserId(currentUserId);

            if (userId == null)
            {
                return (400, "BuildingFloorElevator.InvalidUserId");
            }

            var resultCode = await _repository.BulkSaveAsync(
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(
                    resultCode,
                    "BuildingFloorElevator.BulkSaveSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorSetActiveRequest request)
        {
            if (buildingFloorElevatorId <= 0 ||
                request.BuildingId <= 0)
            {
                return (400, "BuildingFloorElevator.InvalidData");
            }

            var resultCode = await _repository.SetActiveAsync(
                buildingFloorElevatorId,
                request);

            return (
                resultCode,
                GetMessageKey(
                    resultCode,
                    "BuildingFloorElevator.ActiveSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingFloorElevatorId,
            long buildingId)
        {
            if (buildingFloorElevatorId <= 0 || buildingId <= 0)
            {
                return (400, "BuildingFloorElevator.InvalidData");
            }

            var resultCode = await _repository.DeleteAsync(
                buildingFloorElevatorId,
                buildingId);

            return (
                resultCode,
                GetMessageKey(
                    resultCode,
                    "BuildingFloorElevator.DeleteSuccessfully")
            );
        }
    }
}
