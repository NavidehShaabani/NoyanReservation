using TowerApi.Models.UnitParking;
using TowerApi.Repositories.UnitParking;

namespace TowerApi.Services.UnitParking
{
    public class UnitParkingService : IUnitParkingService
    {
        private readonly IUnitParkingRepository _repository;

        public UnitParkingService(IUnitParkingRepository repository)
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
                200 => $"UnitParking.{operation}Successfully",
                400 => "UnitParking.InvalidData",
                404 => "UnitParking.NotFound",
                409 => "UnitParking.Conflict",
                _ => "UnitParking.ServerError"
            };
        }

        private static bool IsValidAllocation(
            int allocationType,
            int? rentalSource)
        {
            if (allocationType == 1)
                return rentalSource == null;

            if (allocationType == 2)
                return rentalSource.HasValue &&
                       (rentalSource.Value == 1 || rentalSource.Value == 2);

            return false;
        }

        private static bool IsValidRentalUnitId(long? rentalUnitId)
        {
            return !rentalUnitId.HasValue || rentalUnitId.Value > 0;
        }

        private static bool IsValidDateRange(
            DateTime startDate,
            DateTime? endDate)
        {
            return startDate != default &&
                   (!endDate.HasValue || endDate.Value >= startDate);
        }

        private static bool IsValidItem(
            long unitId,
            long buildingParkingId,
            int allocationType,
            int? rentalSource,
            long? rentalUnitId,
            DateTime startDate,
            DateTime? endDate)
        {
            return unitId > 0 &&
                   buildingParkingId > 0 &&
                   IsValidAllocation(allocationType, rentalSource) &&
                   IsValidRentalUnitId(rentalUnitId) &&
                   IsValidDateRange(startDate, endDate);
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            UnitParkingGetRequest request)
        {
            if ((request.UnitId.HasValue && request.UnitId.Value <= 0) ||
                (request.BuildingParkingId.HasValue && request.BuildingParkingId.Value <= 0) ||
                (request.AllocationType.HasValue &&
                 request.AllocationType.Value != 1 &&
                 request.AllocationType.Value != 2))
            {
                return (400, "UnitParking.InvalidData", null);
            }

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                "UnitParking.GetSuccessfully",
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id)
        {
            if (id <= 0)
                return (400, "UnitParking.InvalidData", null);

            var result = await _repository.GetByIdAsync(id);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetById"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByUnitIdAsync(
            long unitId,
            UnitParkingGetByUnitIdRequest request)
        {
            if (unitId <= 0)
                return (400, "UnitParking.InvalidData", null);

            var result = await _repository.GetByUnitIdAsync(unitId, request);

            return (
                result.ResultCode,
                "UnitParking.GetByUnitIdSuccessfully",
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            UnitParkingInsertRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitParking.InvalidUserId", null);

            if (!IsValidItem(
                    request.UnitId,
                    request.BuildingParkingId,
                    request.AllocationType,
                    request.RentalSource,
                    request.RentalUnitId,
                    request.StartDate,
                    request.EndDate))
            {
                return (400, "UnitParking.InvalidData", null);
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
            UnitParkingUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitParking.InvalidUserId", null);

            if (id <= 0 ||
                !IsValidItem(
                    request.UnitId,
                    request.BuildingParkingId,
                    request.AllocationType,
                    request.RentalSource,
                    request.RentalUnitId,
                    request.StartDate,
                    request.EndDate))
            {
                return (400, "UnitParking.InvalidData", null);
            }

            var result = await _repository.UpdateAsync(
                id,
                request,
                userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Update"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            UnitParkingBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitParking.InvalidUserId");

            if (request.Items == null || request.Items.Count == 0)
                return (400, "UnitParking.EmptyItems");

            foreach (var item in request.Items)
            {
                if (item.UnitParkingId < 0 ||
                    !IsValidItem(
                        item.UnitId,
                        item.BuildingParkingId,
                        item.AllocationType,
                        item.RentalSource,
                        item.RentalUnitId,
                        item.StartDate,
                        item.EndDate))
                {
                    return (400, "UnitParking.InvalidData");
                }

                if (item.RentalUnitId.HasValue &&
                    item.RentalUnitId.Value == item.UnitId)
                {
                    return (400, "UnitParking.InvalidRentalUnit");
                }
            }

            var duplicateIds = request.Items
                .Where(x => x.UnitParkingId > 0)
                .GroupBy(x => x.UnitParkingId)
                .Any(g => g.Count() > 1);

            if (duplicateIds)
                return (400, "UnitParking.DuplicateIds");

            var resultCode = await _repository.BulkSaveAsync(
                request,
                userId.Value);

            return (
                resultCode,
                resultCode == 200
                    ? "UnitParking.BulkSaveSuccessfully"
                    : GetMessageKey(resultCode, "BulkSave")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long id,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "UnitParking.InvalidUserId");

            if (id <= 0)
                return (400, "UnitParking.InvalidData");

            var resultCode = await _repository.DeleteAsync(id, userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "Delete")
            );
        }
    }
}