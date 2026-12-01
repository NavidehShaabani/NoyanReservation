using TowerApi.Models.Unit;
using TowerApi.Repositories.Unit;

namespace TowerApi.Services.Unit
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _repository;

        public UnitService(IUnitRepository repository)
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
                200 => $"Unit.{operation}Successfully",
                201 => "Unit.CreatedSuccessfully",
                400 => "Unit.InvalidData",
                404 => "Unit.NotFound",
                409 => "Unit.Conflict",
                _ => "Common.InternalServerError"
            };
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            UnitQueryRequest request)
        {
            if (request == null)
                return (400, "Unit.InvalidQuery", null);

            if (request.BuildingId.HasValue && request.BuildingId <= 0)
                return (400, "Building.InvalidId", null);

            if (request.BuildingFloorId.HasValue && request.BuildingFloorId <= 0)
                return (400, "BuildingFloor.InvalidId", null);

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long unitId)
        {
            if (unitId <= 0)
                return (400, "Unit.InvalidId", null);

            var result = await _repository.GetByIdAsync(unitId);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Get"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            UnitInsertRequest request, long currentUserId)
        {
            if (request == null ||
                request.BuildingId <= 0 ||
                string.IsNullOrWhiteSpace(request.UnitNumber) ||
                (request.Area.HasValue && request.Area <= 0))
            {
                return (400, "Unit.InvalidData", null);
            }

            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (401, "Common.Unauthorized", null);

            var result = await _repository.InsertAsync(request, userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Insert"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> UpdateAsync(
            long unitId, UnitUpdateRequest request, long currentUserId)
        {
            if (unitId <= 0)
                return (400, "Unit.InvalidId", null);

            if (request == null ||
                string.IsNullOrWhiteSpace(request.UnitNumber) ||
                (request.Area.HasValue && request.Area <= 0) ||
                (request.BuildingFloorId.HasValue && request.BuildingFloorId <= 0))
            {
                return (400, "Unit.InvalidData", null);
            }

            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (401, "Common.Unauthorized", null);

            var result = await _repository.UpdateAsync(
                unitId, request, userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Update"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> BulkSaveAsync(
            UnitBulkSaveRequest request, long currentUserId)
        {
            if (request?.Items == null || request.Items.Count == 0)
                return (400, "Unit.EmptyItems", null);

            if (request.Items.Any(x =>
                x.BuildingId <= 0 ||
                string.IsNullOrWhiteSpace(x.UnitNumber) ||
                (x.Area.HasValue && x.Area <= 0) ||
                x.UnitId < 0 ||
                (x.BuildingFloorId.HasValue && x.BuildingFloorId <= 0)))
            {
                return (400, "Unit.InvalidData", null);
            }

            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (401, "Common.Unauthorized", null);

            var result = await _repository.BulkSaveAsync(request, userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "BulkSave"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long unitId, bool isActive, long currentUserId)
        {
            if (unitId <= 0)
                return (400, "Unit.InvalidId");

            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (401, "Common.Unauthorized");

            var resultCode = await _repository.SetActiveAsync(
                unitId, isActive, userId.Value);

            return (resultCode, GetMessageKey(resultCode, "SetActive"));
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long unitId, long currentUserId)
        {
            if (unitId <= 0)
                return (400, "Unit.InvalidId");

            var userId = ValidateUserId(currentUserId);
            if (!userId.HasValue)
                return (401, "Common.Unauthorized");

            var resultCode = await _repository.DeleteAsync(unitId, userId.Value);

            return (resultCode, GetMessageKey(resultCode, "Delete"));
        }
    }
}
