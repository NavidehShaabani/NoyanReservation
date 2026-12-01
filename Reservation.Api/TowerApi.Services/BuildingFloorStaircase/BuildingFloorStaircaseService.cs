using TowerApi.Models.BuildingFloorStaircase;
using TowerApi.Repositories.BuildingFloorStaircase;
using TowerApi.Services.Helper;

namespace TowerApi.Services.BuildingFloorStaircase
{
    public class BuildingFloorStaircaseService : IBuildingFloorStaircaseService
    {
        private readonly IBuildingFloorStaircaseRepository _repository;

        public BuildingFloorStaircaseService(
            IBuildingFloorStaircaseRepository repository)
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
                200 or 201 => $"BuildingFloorStaircase.{operation}Successfully",

                400 => "BuildingFloorStaircase.InvalidData",

                404 => "BuildingFloorStaircase.NotFound",

                409 => operation switch
                {
                    "Delete" =>
                        "BuildingFloorStaircase.UsedByUnits",

                    "SetActive" =>
                        "BuildingFloorStaircase.UsedByActiveUnits",

                    "BulkSave" =>
                        "BuildingFloorStaircase.RelationshipConflict",

                    _ =>
                        "BuildingFloorStaircase.RelationshipConflict"
                },

                _ => ApiResponseMessageMapper.GetMessageKey(resultCode)
            };
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingFloorStaircaseQueryRequest request)
        {
            if (request.BuildingId.HasValue && request.BuildingId.Value <= 0)
                return (400, "BuildingFloorStaircase.InvalidData", null);

            if (request.BuildingFloorId.HasValue && request.BuildingFloorId.Value <= 0)
                return (400, "BuildingFloorStaircase.InvalidData", null);

            if (request.BuildingStaircaseId.HasValue &&
                request.BuildingStaircaseId.Value <= 0)
                return (400, "BuildingFloorStaircase.InvalidData", null);

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingFloorStaircaseId)
        {
            if (buildingFloorStaircaseId <= 0)
                return (400, "BuildingFloorStaircase.InvalidId", null);

            var result = await _repository.GetByIdAsync(
                buildingFloorStaircaseId);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetById"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingFloorStaircaseInsertRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingFloorStaircase.InvalidUserId");

            if (request.BuildingId <= 0 ||
                request.BuildingFloorId <= 0 ||
                request.BuildingStaircaseId <= 0)
            {
                return (400, "BuildingFloorStaircase.InvalidData");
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
            long buildingFloorStaircaseId,
            BuildingFloorStaircaseUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingFloorStaircase.InvalidUserId");

            if (buildingFloorStaircaseId <= 0 ||
                request.BuildingFloorId <= 0 ||
                request.BuildingStaircaseId <= 0)
            {
                return (400, "BuildingFloorStaircase.InvalidData");
            }

            var resultCode = await _repository.UpdateAsync(
                buildingFloorStaircaseId,
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Update")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingFloorStaircaseBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingFloorStaircase.InvalidUserId");

            if (request.Items == null || request.Items.Count == 0)
                return (400, "BuildingFloorStaircase.EmptyItems");

            if (request.Items.Any(x =>
                x.BuildingId <= 0 ||
                x.BuildingFloorId <= 0 ||
                x.BuildingStaircaseId <= 0))
            {
                return (400, "BuildingFloorStaircase.InvalidData");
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
            long buildingFloorStaircaseId,
            bool isActive)
        {
            if (buildingFloorStaircaseId <= 0)
                return (400, "BuildingFloorStaircase.InvalidId");

            var resultCode = await _repository.SetActiveAsync(
                buildingFloorStaircaseId,
                isActive);

            return (
                resultCode,
                GetMessageKey(resultCode, "SetActive")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingFloorStaircaseId)
        {
            if (buildingFloorStaircaseId <= 0)
                return (400, "BuildingFloorStaircase.InvalidId");

            var resultCode = await _repository.DeleteAsync(
                buildingFloorStaircaseId);

            return (
                resultCode,
                GetMessageKey(resultCode, "Delete")
            );
        }
    }
}
