using TowerApi.Models.BuildingElevators;
using TowerApi.Repositories.BuildingElevators;
using TowerApi.Services.Helper;

namespace TowerApi.Services.BuildingElevators
{
    public class BuildingElevatorService : IBuildingElevatorService
    {
        private readonly IBuildingElevatorRepository _repository;

        public BuildingElevatorService(
            IBuildingElevatorRepository repository)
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
                200 => $"BuildingElevator.{operation}Successfully",
                400 => "BuildingElevator.InvalidData",
                404 => "BuildingElevator.NotFound",
                409 => "BuildingElevator.DuplicateCode",
                _ => "Common.InternalServerError"
            };
        }

        private static bool IsValidElevatorData(
            string? code,
            string? name,
            int? capacity,
            decimal? maxWeight,
            int displayOrder)
        {
            return
                !string.IsNullOrWhiteSpace(code) &&
                code.Trim().Length <= 60 &&
                !string.IsNullOrWhiteSpace(name) &&
                name.Trim().Length <= 200 &&
                (!capacity.HasValue || capacity.Value > 0) &&
                (!maxWeight.HasValue || maxWeight.Value > 0) &&
                displayOrder > 0;
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingElevatorQueryRequest request)
        {
            if (request == null || request.BuildingId <= 0)
                return (400, "BuildingElevator.InvalidQuery", null);

            if (request.PageNumber < 1 ||
                request.PageSize < 1 ||
                request.PageSize > 500)
            {
                return (400, "BuildingElevator.InvalidPagination", null);
            }

            if (request.ElevatorType.HasValue &&
                (request.ElevatorType.Value < 1 ||
                 request.ElevatorType.Value > 7))
            {
                return (400, "BuildingElevator.InvalidType", null);
            }

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long buildingElevatorId, long buildingId)
        {
            if (buildingElevatorId <= 0 || buildingId <= 0)
                return (400, "BuildingElevator.InvalidId", null);

            var result = await _repository.GetByIdAsync(
                buildingElevatorId, buildingId);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> InsertAsync(
            BuildingElevatorInsertRequest request,
            long currentUserId)
        {
            if (request == null ||
                request.BuildingId <= 0 ||
                !IsValidElevatorData(
                    request.ElevatorCode,
                    request.ElevatorName,
                    request.Capacity,
                    request.MaxWeight,
                    request.DisplayOrder))
            {
                return (400, "BuildingElevator.InvalidData");
            }

            if (request.ElevatorNameEn?.Length > 200 ||
                request.Description?.Length > 1000)
            {
                return (400, "BuildingElevator.InvalidData");
            }

            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (401, "Common.Unauthorized");

            var resultCode = await _repository.InsertAsync(
                request, userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Insert")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long buildingElevatorId,
            BuildingElevatorUpdateRequest request,
            long currentUserId)
        {
            if (buildingElevatorId <= 0 ||
                request == null ||
                request.BuildingId <= 0 ||
                !IsValidElevatorData(
                    request.ElevatorCode,
                    request.ElevatorName,
                    request.Capacity,
                    request.MaxWeight,
                    request.DisplayOrder))
            {
                return (400, "BuildingElevator.InvalidData");
            }

            if (request.ElevatorNameEn?.Length > 200 ||
                request.Description?.Length > 1000)
            {
                return (400, "BuildingElevator.InvalidData");
            }

            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (401, "Common.Unauthorized");

            var resultCode = await _repository.UpdateAsync(
                buildingElevatorId,
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Update")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingElevatorBulkSaveRequest request,
            long currentUserId)
        {
            if (request?.Items == null || request.Items.Count == 0)
                return (400, "BuildingElevator.EmptyItems");

            if (request.Items.Any(x =>
                x.BuildingId <= 0 ||
                (x.BuildingElevatorId.HasValue &&
                 x.BuildingElevatorId.Value < 0) ||
                !IsValidElevatorData(
                    x.ElevatorCode,
                    x.ElevatorName,
                    x.Capacity,
                    x.MaxWeight,
                    x.DisplayOrder) ||
                x.ElevatorNameEn?.Length > 200 ||
                x.Description?.Length > 1000))
            {
                return (400, "BuildingElevator.InvalidData");
            }

            // پروسیجر برای تکرار BuildingId و ElevatorCode در خود درخواست
            // کد 400 برمی‌گرداند.
            var duplicateItems = request.Items
                .GroupBy(x => new
                {
                    x.BuildingId,
                    Code = x.ElevatorCode.Trim()
                })
                .Any(g => g.Count() > 1);

            if (duplicateItems)
                return (400, "BuildingElevator.DuplicateItems");

            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (401, "Common.Unauthorized");

            var resultCode = await _repository.BulkSaveAsync(
                request, userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "BulkSave")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long buildingElevatorId,
            long buildingId,
            bool isActive,
            long currentUserId)
        {
            if (buildingElevatorId <= 0 || buildingId <= 0)
                return (400, "BuildingElevator.InvalidId");

            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (401, "Common.Unauthorized");

            var resultCode = await _repository.SetActiveAsync(
                buildingElevatorId,
                buildingId,
                isActive,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "SetActive")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingElevatorId,
            long buildingId,
            long currentUserId)
        {
            if (buildingElevatorId <= 0 || buildingId <= 0)
                return (400, "BuildingElevator.InvalidId");

            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (401, "Common.Unauthorized");

            var resultCode = await _repository.DeleteAsync(
                buildingElevatorId,
                buildingId,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Delete")
            );
        }
    }
}
