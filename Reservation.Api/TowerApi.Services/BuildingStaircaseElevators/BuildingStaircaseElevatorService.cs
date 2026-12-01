using TowerApi.Models.BuildingStaircaseElevators;
using TowerApi.Repositories.BuildingStaircaseElevators;
using TowerApi.Services.Helper;

namespace TowerApi.Services.BuildingStaircaseElevators
{
    public class BuildingStaircaseElevatorService
            : IBuildingStaircaseElevatorService
    {
        private readonly IBuildingStaircaseElevatorRepository _repository;

        public BuildingStaircaseElevatorService(
            IBuildingStaircaseElevatorRepository repository)
        {
            _repository = repository;
        }

        private static int? ValidateUserId(long currentUserId)
        {
            if (currentUserId <= 0 || currentUserId > int.MaxValue)
                return null;

            return (int)currentUserId;
        }

        private static string GetMessageKey(int resultCode, string operation)
        {
            return resultCode switch
            {
                200 => $"BuildingStaircaseElevator.{operation}Successfully",

                400 => "BuildingStaircaseElevator.InvalidData",

                404 => "BuildingStaircaseElevator.NotFound",

                409 => operation switch
                {
                    "Active" =>
                        "BuildingStaircaseElevator.CannotActivate",

                    _ =>
                        "BuildingStaircaseElevator.RelationshipConflict"
                },

                _ => ApiResponseMessageMapper.GetMessageKey(resultCode)
            };
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingStaircaseElevatorGetRequest request)
        {
            if (request.BuildingId <= 0 ||
                request.PageNumber < 1 ||
                request.PageSize < 1 ||
                request.PageSize > 500 ||
                (request.BuildingStaircaseId.HasValue &&
                 request.BuildingStaircaseId.Value <= 0) ||
                (request.BuildingElevatorId.HasValue &&
                 request.BuildingElevatorId.Value <= 0))
            {
                return (
                    400,
                    "BuildingStaircaseElevator.InvalidData",
                    null
                );
            }

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingStaircaseElevatorId,
            long buildingId)
        {
            if (buildingStaircaseElevatorId <= 0 || buildingId <= 0)
            {
                return (
                    400,
                    "BuildingStaircaseElevator.InvalidData",
                    null
                );
            }

            var result = await _repository.GetByIdAsync(
                buildingStaircaseElevatorId,
                buildingId);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetById"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingStaircaseElevatorInsertRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingStaircaseElevator.InvalidUserId");

            if (request.BuildingId <= 0 ||
                request.BuildingStaircaseId <= 0 ||
                request.BuildingElevatorId <= 0)
            {
                return (400, "BuildingStaircaseElevator.InvalidData");
            }

            var resultCode = await _repository.InsertAsync(
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Insert")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingStaircaseElevatorId,
            BuildingStaircaseElevatorUpdateRequest request)
        {
            if (buildingStaircaseElevatorId <= 0 ||
                request.BuildingId <= 0 ||
                request.BuildingStaircaseId <= 0 ||
                request.BuildingElevatorId <= 0)
            {
                return (400, "BuildingStaircaseElevator.InvalidData");
            }

            var resultCode = await _repository.UpdateAsync(
                buildingStaircaseElevatorId,
                request);

            return (
                resultCode,
                GetMessageKey(resultCode, "Update")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingStaircaseElevatorBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingStaircaseElevator.InvalidUserId");

            if (request.Items == null || request.Items.Count == 0)
                return (400, "BuildingStaircaseElevator.EmptyItems");

            if (request.Items.Any(x =>
                x.BuildingId <= 0 ||
                x.BuildingStaircaseId <= 0 ||
                x.BuildingElevatorId <= 0 ||
                (x.BuildingStaircaseElevatorId.HasValue &&
                 x.BuildingStaircaseElevatorId.Value < 0)))
            {
                return (400, "BuildingStaircaseElevator.InvalidData");
            }

            var resultCode = await _repository.BulkSaveAsync(
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "BulkSave")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingStaircaseElevatorId,
            long buildingId,
            bool isActive)
        {
            if (buildingStaircaseElevatorId <= 0 || buildingId <= 0)
                return (400, "BuildingStaircaseElevator.InvalidData");

            var resultCode = await _repository.SetActiveAsync(
                buildingStaircaseElevatorId,
                buildingId,
                isActive);

            return (
                resultCode,
                GetMessageKey(resultCode, "Active")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingStaircaseElevatorId,
            long buildingId)
        {
            if (buildingStaircaseElevatorId <= 0 || buildingId <= 0)
                return (400, "BuildingStaircaseElevator.InvalidData");

            var resultCode = await _repository.DeleteAsync(
                buildingStaircaseElevatorId,
                buildingId);

            return (
                resultCode,
                GetMessageKey(resultCode, "Delete")
            );
        }
    }
}
