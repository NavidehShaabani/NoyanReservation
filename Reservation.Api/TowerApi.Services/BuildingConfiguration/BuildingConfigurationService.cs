using TowerApi.Models.BuildingConfigurations;
using TowerApi.Repositories.BuildingConfigurations;

namespace TowerApi.Services.BuildingConfigurations
{
    public class BuildingConfigurationService
        : IBuildingConfigurationService
    {
        private const int SuccessCode = 200;
        private const int CreatedCode = 201;
        private const int InvalidInputCode = 400;

        private readonly IBuildingConfigurationRepository _repository;

        public BuildingConfigurationService(
            IBuildingConfigurationRepository repository)
        {
            _repository = repository;
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> AddAsync(
            BuildingConfigurationCreateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (InvalidInputCode, "Common.InvalidUserId", null);

            var validation = ValidateCreateRequest(request);

            if (validation is not null)
                return (InvalidInputCode, validation, null);

            var result = await _repository.AddAsync(request, userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Add"),
                result.Data);
        }

        public async Task<(int ResultCode, string MessageKey)> EditAsync(
            long id,
            BuildingConfigurationUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (InvalidInputCode, "Common.InvalidUserId");

            if (id <= 0)
                return (InvalidInputCode, "BuildingConfiguration.InvalidId");

            var validation = ValidateUpdateRequest(request);

            if (validation is not null)
                return (InvalidInputCode, validation);

            var resultCode = await _repository.EditAsync(
                id,
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Edit"));
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long id,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (InvalidInputCode, "Common.InvalidUserId");

            if (id <= 0)
                return (InvalidInputCode, "BuildingConfiguration.InvalidId");

            var resultCode = await _repository.DeleteAsync(
                id,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Delete"));
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id)
        {
            if (id <= 0)
            {
                return (
                    InvalidInputCode,
                    "BuildingConfiguration.InvalidId",
                    null);
            }

            var result = await _repository.GetByIdAsync(id);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetById"),
                result.Data);
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetListAsync(
            BuildingConfigurationQueryRequest request)
        {
            if (request is null)
            {
                return (
                    InvalidInputCode,
                    "Common.InvalidInput",
                    null);
            }

            if (request.BuildingId.HasValue && request.BuildingId.Value <= 0)
            {
                return (
                    InvalidInputCode,
                    "Building.InvalidId",
                    null);
            }

            var result = await _repository.GetListAsync(request);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetList"),
                result.Data);
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            BuildingConfigurationBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (userId is null)
                return (InvalidInputCode, "Common.InvalidUserId");

            if (request?.Items is null || request.Items.Count == 0)
            {
                return (
                    InvalidInputCode,
                    "BuildingConfiguration.EmptyBulkItems");
            }

            // تکرار BuildingId در رکوردهای جدید
            var duplicateNewBuildings = request.Items
                .Where(x => !x.BuildingConfigurationId.HasValue ||
                            x.BuildingConfigurationId.Value == 0)
                .GroupBy(x => x.BuildingId)
                .Any(g => g.Count() > 1);

            if (duplicateNewBuildings)
            {
                return (
                    409,
                    "BuildingConfiguration.DuplicateBuildingInRequest");
            }

            // تکرار شناسه تنظیمات در درخواست
            var duplicateConfigurationIds = request.Items
                .Where(x => x.BuildingConfigurationId.GetValueOrDefault() > 0)
                .GroupBy(x => x.BuildingConfigurationId)
                .Any(g => g.Count() > 1);

            if (duplicateConfigurationIds)
            {
                return (
                    409,
                    "BuildingConfiguration.DuplicateConfigurationIds");
            }

            foreach (var item in request.Items)
            {
                var validation = ValidateBulkItem(item);

                if (validation is not null)
                    return (InvalidInputCode, validation);
            }

            var resultCode = await _repository.BulkSaveAsync(
                request.Items,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "BulkSave"));
        }

        private static int? ValidateUserId(long currentUserId)
        {
            if (currentUserId <= 0 || currentUserId > int.MaxValue)
                return null;

            return (int)currentUserId;
        }

        private static string? ValidateCreateRequest(
            BuildingConfigurationCreateRequest? request)
        {
            if (request is null)
                return "Common.InvalidInput";

            if (request.BuildingId <= 0)
                return "Building.InvalidId";

            return ValidateConfigurationValues(
                request.BasementFloorCount,
                request.GroundFloorCount,
                request.AboveGroundFloorCount,
                request.StaircaseCount,
                request.ElevatorCount,
                request.DefaultUnitsPerFloor,
                request.FloorNamingType,
                request.UnitNamingType,
                request.UnitLetterStart,
                request.UnitLetterEnd);
        }

        private static string? ValidateUpdateRequest(
            BuildingConfigurationUpdateRequest? request)
        {
            if (request is null)
                return "Common.InvalidInput";

            return ValidateConfigurationValues(
                request.BasementFloorCount,
                request.GroundFloorCount,
                request.AboveGroundFloorCount,
                request.StaircaseCount,
                request.ElevatorCount,
                request.DefaultUnitsPerFloor,
                request.FloorNamingType,
                request.UnitNamingType,
                request.UnitLetterStart,
                request.UnitLetterEnd);
        }

        private static string? ValidateBulkItem(
            BuildingConfigurationBulkItem? item)
        {
            if (item is null)
                return "Common.InvalidInput";

            if (item.BuildingConfigurationId.HasValue &&
                item.BuildingConfigurationId.Value < 0)
            {
                return "BuildingConfiguration.InvalidId";
            }

            if (item.BuildingId <= 0)
                return "Building.InvalidId";

            return ValidateConfigurationValues(
                item.BasementFloorCount,
                item.GroundFloorCount,
                item.AboveGroundFloorCount,
                item.StaircaseCount,
                item.ElevatorCount,
                item.DefaultUnitsPerFloor,
                item.FloorNamingType,
                item.UnitNamingType,
                item.UnitLetterStart,
                item.UnitLetterEnd);
        }

        private static string? ValidateConfigurationValues(
            int basementFloorCount,
            int groundFloorCount,
            int aboveGroundFloorCount,
            int staircaseCount,
            int elevatorCount,
            int defaultUnitsPerFloor,
            int floorNamingType,
            int unitNamingType,
            string? unitLetterStart,
            string? unitLetterEnd)
        {
            if (basementFloorCount < 0 ||
                groundFloorCount < 0 ||
                aboveGroundFloorCount < 0 ||
                staircaseCount < 0 ||
                elevatorCount < 0 ||
                defaultUnitsPerFloor < 0)
            {
                return "BuildingConfiguration.InvalidCount";
            }

            //if (floorNamingType is not (1 or 2 or 3) ||
            //    unitNamingType is not (1 or 2 or 3))
            //{
            //    return "BuildingConfiguration.InvalidNamingType";
            //}

            if (!IsValidLetter(unitLetterStart) ||
                !IsValidLetter(unitLetterEnd))
            {
                return "BuildingConfiguration.InvalidUnitLetter";
            }

            return null;
        }

        private static bool IsValidLetter(string? value)
        {
            return string.IsNullOrEmpty(value) || value.Length == 1;
        }

        private static string GetMessageKey(
            int resultCode,
            string operation)
        {
            if (resultCode == 200 || resultCode == 201)
            {
                return operation switch
                {
                    "Add" => "BuildingConfiguration.CreatedSuccessfully",
                    "Edit" => "BuildingConfiguration.UpdatedSuccessfully",
                    "Delete" => "BuildingConfiguration.DeletedSuccessfully",
                    "GetById" => "BuildingConfiguration.GetSuccessfully",
                    "GetList" => "BuildingConfiguration.GetListSuccessfully",
                    "BulkSave" => "BuildingConfiguration.BulkSaveSuccessfully",
                    _ => "Common.OperationSuccessfully"
                };
            }

            return resultCode switch
            {
                400 => "Common.InvalidInput",
                404 => operation == "Add"
                    ? "BuildingConfiguration.BuildingNotFound"
                    : "BuildingConfiguration.ConfigurationNotFound",
                409 => operation == "Add"
                    ? "BuildingConfiguration.AlreadyExists"
                    : "BuildingConfiguration.Conflict",
                _ => "Common.InternalServerError"
            };
        }
    }
}