using TowerApi.Models.BuildingStaircase;
using TowerApi.Repositories.BuildingStaircase;
using TowerApi.Services.Helper;

namespace TowerApi.Services.BuildingStaircase
{
    public class BuildingStaircaseService : IBuildingStaircaseService
    {
        private readonly IBuildingStaircaseRepository _repository;

        public BuildingStaircaseService(IBuildingStaircaseRepository repository)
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
                200 or 201 => $"BuildingStaircase.{operation}Successfully",
                400 => "BuildingStaircase.InvalidData",
                404 => "BuildingStaircase.NotFound",
                409 => operation switch
                {
                    "Delete" => "BuildingStaircase.HasDependencies",
                    "SetActive" => "BuildingStaircase.AssignedToActiveUnits",
                    _ => "BuildingStaircase.DuplicateCode"
                },
                _ => ApiResponseMessageMapper.GetMessageKey(resultCode)
            };
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingStaircaseQueryRequest request)
        {
            if (request.BuildingId.HasValue && request.BuildingId.Value <= 0)
                return (400, "BuildingStaircase.InvalidBuildingId", null);

            if (request.StaircaseType.HasValue && request.StaircaseType.Value <= 0)
                return (400, "BuildingStaircase.InvalidType", null);

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingStaircaseId)
        {
            if (buildingStaircaseId <= 0)
                return (400, "BuildingStaircase.InvalidId", null);

            var result = await _repository.GetByIdAsync(buildingStaircaseId);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingStaircaseInsertRequest request, long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (400, "BuildingStaircase.InvalidUserId");

            if (request.BuildingId <= 0 ||
                string.IsNullOrWhiteSpace(request.StaircaseCode) ||
                string.IsNullOrWhiteSpace(request.StaircaseName) ||
                request.DisplayOrder <= 0)
                return (400, "BuildingStaircase.InvalidData");

            var resultCode = await _repository.InsertAsync(request, userId.Value);

            return (resultCode, GetMessageKey(resultCode, "Insert"));
        }

        public async Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingStaircaseId,
            BuildingStaircaseUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (400, "BuildingStaircase.InvalidUserId");

            if (buildingStaircaseId <= 0 ||
                string.IsNullOrWhiteSpace(request.StaircaseCode) ||
                string.IsNullOrWhiteSpace(request.StaircaseName) ||
                request.DisplayOrder <= 0)
                return (400, "BuildingStaircase.InvalidData");

            var resultCode = await _repository.UpdateAsync(
                buildingStaircaseId, request, userId.Value);

            return (resultCode, GetMessageKey(resultCode, "Update"));
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingStaircaseBulkSaveRequest request, long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (400, "BuildingStaircase.InvalidUserId");

            if (request.Items == null || request.Items.Count == 0)
                return (400, "BuildingStaircase.EmptyItems");

            if (request.Items.Any(x =>
                x.BuildingId <= 0 ||
                x.DisplayOrder <= 0 ||
                string.IsNullOrWhiteSpace(x.StaircaseCode) ||
                string.IsNullOrWhiteSpace(x.StaircaseName)))
                return (400, "BuildingStaircase.InvalidData");

            var resultCode = await _repository.BulkSaveAsync(request, userId.Value);

            return (resultCode, GetMessageKey(resultCode, "BulkSave"));
        }

        public async Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingStaircaseId, bool isActive, long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (400, "BuildingStaircase.InvalidUserId");

            if (buildingStaircaseId <= 0)
                return (400, "BuildingStaircase.InvalidId");

            var resultCode = await _repository.SetActiveAsync(
                buildingStaircaseId, isActive, userId.Value);

            return (resultCode, GetMessageKey(resultCode, "SetActive"));
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingStaircaseId, long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (400, "BuildingStaircase.InvalidUserId");

            if (buildingStaircaseId <= 0)
                return (400, "BuildingStaircase.InvalidId");

            var resultCode = await _repository.DeleteAsync(
                buildingStaircaseId, userId.Value);

            return (resultCode, GetMessageKey(resultCode, "Delete"));
        }
    }
}
