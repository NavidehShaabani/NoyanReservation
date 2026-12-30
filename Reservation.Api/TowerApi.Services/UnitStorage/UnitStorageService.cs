using TowerApi.Models.UnitStorage;
using TowerApi.Repositories.UnitStorage;

namespace TowerApi.Services.UnitStorage
{
    public class UnitStorageService : IUnitStorageService
    {
        private readonly IUnitStorageRepository _repository;

        public UnitStorageService(IUnitStorageRepository repository)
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
                200 => $"UnitStorage.{operation}Successfully",
                400 => "UnitStorage.InvalidData",
                404 => "UnitStorage.NotFound",
                409 => "UnitStorage.Conflict",
                _ => "UnitStorage.ServerError"
            };
        }

        private static bool IsValidAllocation(
            int allocationType,
            int? rentalSource,
            long? rentalUnitId,
            DateTime startDate,
            DateTime? endDate,
            string? description)
        {
            if (allocationType is not (1 or 2))
                return false;

            if (allocationType == 1 && rentalSource.HasValue)
                return false;

            if (allocationType == 2 &&
                (!rentalSource.HasValue || rentalSource.Value is not (1 or 2)))
                return false;

            if (rentalUnitId.HasValue &&
                (allocationType != 2 || rentalUnitId.Value <= 0))
                return false;

            if (endDate.HasValue && endDate.Value < startDate)
                return false;

            if (description?.Length > 1000)
                return false;

            return true;
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            UnitStorageGetRequest request)
        {
            if ((request.UnitId.HasValue && request.UnitId <= 0) ||
                (request.BuildingStorageId.HasValue && request.BuildingStorageId <= 0) ||
                (request.AllocationType.HasValue &&
                 request.AllocationType is not (1 or 2)))
            {
                return (400, "UnitStorage.InvalidData", null);
            }

            var data = await _repository.GetAsync(request);

            return (200, "UnitStorage.GetSuccessfully", data);
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id)
        {
            if (id <= 0)
                return (400, "UnitStorage.InvalidData", null);

            var result = await _repository.GetByIdAsync(id);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetById"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByUnitIdAsync(
            long unitId,
            UnitStorageGetByUnitIdRequest request)
        {
            if (unitId <= 0)
                return (400, "UnitStorage.InvalidData", null);

            var data = await _repository.GetByUnitIdAsync(unitId, request);

            return (200, "UnitStorage.GetByUnitIdSuccessfully", data);
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            UnitStorageInsertRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitStorage.InvalidUserId", null);

            if (request.UnitId <= 0 ||
                request.BuildingStorageId <= 0 ||
                !IsValidAllocation(
                    request.AllocationType,
                    request.RentalSource,
                    request.RentalUnitId,
                    request.StartDate,
                    request.EndDate,
                    request.AllocationDescription))
            {
                return (400, "UnitStorage.InvalidData", null);
            }

            var result = await _repository.InsertAsync(request, userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Insert"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> UpdateAsync(
            long id,
            UnitStorageUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitStorage.InvalidUserId", null);

            if (id <= 0 ||
                request.UnitId <= 0 ||
                request.BuildingStorageId <= 0 ||
                !IsValidAllocation(
                    request.AllocationType,
                    request.RentalSource,
                    request.RentalUnitId,
                    request.StartDate,
                    request.EndDate,
                    request.AllocationDescription))
            {
                return (400, "UnitStorage.InvalidData", null);
            }

            var result = await _repository.UpdateAsync(
                id, request, userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Update"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            UnitStorageBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitStorage.InvalidUserId");

            if (request.Items == null || request.Items.Count == 0)
                return (400, "UnitStorage.EmptyItems");

            if (request.Items.Any(x =>
                x.UnitStorageId < 0 ||
                x.UnitId <= 0 ||
                x.BuildingStorageId <= 0 ||
                !IsValidAllocation(
                    x.AllocationType,
                    x.RentalSource,
                    x.RentalUnitId,
                    x.StartDate,
                    x.EndDate,
                    x.AllocationDescription)))
            {
                return (400, "UnitStorage.InvalidData");
            }

            var duplicateIds = request.Items
                .Where(x => x.UnitStorageId > 0)
                .GroupBy(x => x.UnitStorageId)
                .Any(g => g.Count() > 1);

            if (duplicateIds)
                return (400, "UnitStorage.DuplicateIds");

            var resultCode = await _repository.BulkSaveAsync(
                request, userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "BulkSave")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long id,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitStorage.InvalidUserId");

            if (id <= 0)
                return (400, "UnitStorage.InvalidData");

            var resultCode = await _repository.DeleteAsync(id, userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Delete")
            );
        }
    }
}