
using TowerApi.Models.BuildingFloor;
using TowerApi.Repositories.BuildingFloor;

namespace TowerApi.Services.BuildingFloor
{
    public class BuildingFloorService : IBuildingFloorService
    {
        private readonly IBuildingFloorRepository _repository;

        public BuildingFloorService(
            IBuildingFloorRepository repository)
        {
            _repository = repository;
        }

        public async Task<(int ResultCode, string MessageKey)> AddAsync(
            BuildingFloorCreateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (400, "Common.InvalidUserId");

            var validation = ValidateCreateRequest(request);

            if (validation is not null)
                return (400, validation);

            var result = await _repository.AddAsync(request, userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Add"));
        }

        public async Task<(int ResultCode, string MessageKey)> EditAsync(
            long id,
            BuildingFloorUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (400, "Common.InvalidUserId");

            if (id <= 0)
                return (400, "BuildingFloor.InvalidId");

            var validation = ValidateUpdateRequest(request);

            if (validation is not null)
                return (400, validation);

            var resultCode = await _repository.EditAsync(
                id,
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Edit"));
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(long id)
        {
            if (id <= 0)
                return (400, "BuildingFloor.InvalidId");

            var resultCode = await _repository.DeleteAsync(id);

            return (
                resultCode,
                GetMessageKey(resultCode, "Delete"));
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id)
        {
            if (id <= 0)
                return (400, "BuildingFloor.InvalidId", null);

            var result = await _repository.GetByIdAsync(id);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetById"),
                result.Data);
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetListAsync(
            BuildingFloorQueryRequest request)
        {
            if (request is null)
                return (400, "Common.InvalidInput", null);

            if (request.BuildingId.HasValue && request.BuildingId.Value <= 0)
                return (400, "Building.InvalidId", null);

            var result = await _repository.GetListAsync(request);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetList"),
                result.Data);
        }

        public async Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long id,
            BuildingFloorActiveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (400, "Common.InvalidUserId");

            if (id <= 0)
                return (400, "BuildingFloor.InvalidId");

            if (request is null)
                return (400, "Common.InvalidInput");

            var resultCode = await _repository.SetActiveAsync(
                id,
                request.IsActive,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "SetActive"));
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingFloorBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (400, "Common.InvalidUserId");

            if (request?.Items is null || request.Items.Count == 0)
                return (400, "BuildingFloor.EmptyBulkItems");

            if (request.Items.Any(x =>
                    x.BuildingFloorId.HasValue &&
                    x.BuildingFloorId.Value < 0))
            {
                return (400, "BuildingFloor.InvalidId");
            }

            foreach (var item in request.Items)
            {
                var validation = ValidateBulkItem(item);

                if (validation is not null)
                    return (400, validation);
            }

            var duplicateFloorNumbers = request.Items
                .GroupBy(x => new { x.BuildingId, x.FloorNumber })
                .Any(g => g.Count() > 1);

            if (duplicateFloorNumbers)
                return (409, "BuildingFloor.DuplicateFloorNumber");

            var duplicateFloorCodes = request.Items
                .GroupBy(x => new
                {
                    x.BuildingId,
                    FloorCode = x.FloorCode.Trim()
                })
                .Any(g => g.Count() > 1);

            if (duplicateFloorCodes)
                return (409, "BuildingFloor.DuplicateFloorCode");

            var resultCode = await _repository.BulkSaveAsync(
                request.Items,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "BulkSave"));
        }
        public async Task<(int ResultCode, string MessageKey)> DeleteByBuildingIdAsync(
            long buildingId,
            bool isAcceptor)
        {
            if (buildingId <= 0)
                return (400, "BuildingFloors.InvalidBuildingId");

            var resultCode = await _repository.DeleteByBuildingIdAsync(
                buildingId,
                isAcceptor);

            var messageKey = resultCode switch
            {
                200 when isAcceptor =>
                    "BuildingFloors.DeleteByBuildingIdWithDependenciesSuccessfully",

                200 =>
                    "BuildingFloors.DeleteByBuildingIdSuccessfully",

                404 =>
                    "BuildingFloors.NotFound",

                409 =>
                    "BuildingFloors.HasDependencies",

                _ =>
                    "Common.InternalServerError"
            };

            return (resultCode, messageKey);
        }
        private static int? ValidateUserId(long currentUserId)
        {
            if (currentUserId <= 0 || currentUserId > int.MaxValue)
                return null;

            return (int)currentUserId;
        }

        private static string? ValidateCreateRequest(
            BuildingFloorCreateRequest? request)
        {
            if (request is null)
                return "Common.InvalidInput";

            if (request.BuildingId <= 0)
                return "Building.InvalidId";

            return ValidateFloorValues(
                request.MaxUnits,
                request.FloorCode,
                request.FloorName);
        }

        private static string? ValidateUpdateRequest(
            BuildingFloorUpdateRequest? request)
        {
            if (request is null)
                return "Common.InvalidInput";

            return ValidateFloorValues(
                request.MaxUnits,
                request.FloorCode,
                request.FloorName);
        }

        private static string? ValidateBulkItem(
            BuildingFloorBulkItem? item)
        {
            if (item is null)
                return "Common.InvalidInput";

            if (item.BuildingId <= 0)
                return "Building.InvalidId";

            return ValidateFloorValues(
                item.MaxUnits,
                item.FloorCode,
                item.FloorName);
        }

        private static string? ValidateFloorValues(
            int maxUnits,
            string? floorCode,
            string? floorName)
        {
            if (maxUnits <= 0)
                return "BuildingFloor.InvalidMaxUnits";

            if (string.IsNullOrWhiteSpace(floorCode) ||
                floorCode.Trim().Length > 40)
            {
                return "BuildingFloor.InvalidFloorCode";
            }

            if (string.IsNullOrWhiteSpace(floorName) ||
                floorName.Trim().Length > 200)
            {
                return "BuildingFloor.InvalidFloorName";
            }

            return null;
        }

        private static string GetMessageKey(
            int resultCode,
            string operation)
        {
            if (resultCode == 200 || resultCode == 201)
            {
                return operation switch
                {
                    "Add" => "BuildingFloor.CreatedSuccessfully",
                    "Edit" => "BuildingFloor.UpdatedSuccessfully",
                    "Delete" => "BuildingFloor.DeletedSuccessfully",
                    "GetById" => "BuildingFloor.GetSuccessfully",
                    "GetList" => "BuildingFloor.GetListSuccessfully",
                    "SetActive" => "BuildingFloor.StatusUpdatedSuccessfully",
                    "BulkSave" => "BuildingFloor.BulkSaveSuccessfully",
                    _ => "Common.OperationSuccessfully"
                };
            }

            return resultCode switch
            {
                400 => "BuildingFloor.InvalidData",
                404 => operation == "Add"
                    ? "BuildingFloor.BuildingNotFound"
                    : "BuildingFloor.NotFound",

                409 => GetConflictMessageKey(operation),

                _ => "Common.InternalServerError"
            };
        }

        private static string GetConflictMessageKey(string operation)
        {
            return operation switch
            {
                "Add" or "Edit" =>
                    "BuildingFloor.DuplicateFloorNumberOrCode",

                "SetActive" =>
                    "BuildingFloor.HasActiveUnits",

                "Delete" =>
                    "BuildingFloor.HasDependentRecords",

                "BulkSave" =>
                    "BuildingFloor.Conflict",

                _ => "BuildingFloor.Conflict"
            };
        }
    }
}
