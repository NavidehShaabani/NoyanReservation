using TowerApi.Models.BuildingParkings;
using TowerApi.Repositories.BuildingParkings;

namespace TowerApi.Services.BuildingParkings
{
    public class BuildingParkingService : IBuildingParkingService
    {
        private readonly IBuildingParkingRepository _repository;

        public BuildingParkingService(
            IBuildingParkingRepository repository)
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
                200 => $"BuildingParking.{operation}Successfully",
                400 => "BuildingParking.InvalidData",
                404 => "BuildingParking.NotFound",
                409 => "BuildingParking.Conflict",
                500 => "BuildingParking.ServerError",
                _ => "BuildingParking.OperationFailed"
            };
        }

        private static bool IsValidParkingNumber(string? parkingNumber)
        {
            return !string.IsNullOrWhiteSpace(parkingNumber)
                   && parkingNumber.Trim().Length <= 50;
        }

        public async Task<(
            int ResultCode,
            string MessageKey,
            object? Data)> GetAsync(
            BuildingParkingGetRequest request)
        {
            if (request.BuildingId.HasValue &&
                request.BuildingId.Value <= 0)
            {
                return (
                    400,
                    "BuildingParking.InvalidData",
                    null);
            }

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                "BuildingParking.GetSuccessfully",
                result.Data);
        }

        public async Task<(
            int ResultCode,
            string MessageKey,
            object? Data)> GetByIdAsync(long buildingParkingId)
        {
            if (buildingParkingId <= 0)
            {
                return (
                    400,
                    "BuildingParking.InvalidData",
                    null);
            }

            var result = await _repository.GetByIdAsync(buildingParkingId);

            return (
                result.ResultCode,
                result.ResultCode == 200
                    ? "BuildingParking.GetByIdSuccessfully"
                    : "BuildingParking.NotFound",
                result.Data);
        }

        public async Task<(
            int ResultCode,
            string MessageKey,
            object? Data)> InsertAsync(
            BuildingParkingInsertRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
            {
                return (
                    400,
                    "BuildingParking.InvalidUserId",
                    null);
            }

            if (request.BuildingId <= 0 ||
                (request.BuildingFloorId.HasValue &&
                 request.BuildingFloorId.Value <= 0) ||
                !IsValidParkingNumber(request.ParkingNumber))
            {
                return (
                    400,
                    "BuildingParking.InvalidData",
                    null);
            }

            var result = await _repository.InsertAsync(
                request,
                userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Insert"),
                result.Data);
        }

        public async Task<(
            int ResultCode,
            string MessageKey,
            object? Data)> UpdateAsync(
            long buildingParkingId,
            BuildingParkingUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
            {
                return (
                    400,
                    "BuildingParking.InvalidUserId",
                    null);
            }

            if (buildingParkingId <= 0 ||
                request.BuildingId <= 0 ||
                (request.BuildingFloorId.HasValue &&
                 request.BuildingFloorId.Value <= 0) ||
                !IsValidParkingNumber(request.ParkingNumber))
            {
                return (
                    400,
                    "BuildingParking.InvalidData",
                    null);
            }

            var result = await _repository.UpdateAsync(
                buildingParkingId,
                request,
                userId.Value);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "Update"),
                result.Data);
        }

        public async Task<(
            int ResultCode,
            string MessageKey)> BulkSaveAsync(
            BuildingParkingBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
            {
                return (
                    400,
                    "BuildingParking.InvalidUserId");
            }

            if (request.Items == null || request.Items.Count == 0)
            {
                return (
                    400,
                    "BuildingParking.EmptyItems");
            }

            if (request.Items.Any(x =>
                x.BuildingParkingId < 0 ||
                x.BuildingId <= 0 ||
                (x.BuildingFloorId.HasValue &&
                 x.BuildingFloorId.Value <= 0) ||
                !IsValidParkingNumber(x.ParkingNumber)))
            {
                return (
                    400,
                    "BuildingParking.InvalidData");
            }

            var duplicateParkingNumbers = request.Items
                .GroupBy(x => new
                {
                    x.BuildingId,
                    ParkingNumber = x.ParkingNumber.Trim()
                })
                .Any(g => g.Count() > 1);

            var duplicateIds = request.Items
                .Where(x => x.BuildingParkingId > 0)
                .GroupBy(x => x.BuildingParkingId)
                .Any(g => g.Count() > 1);

            if (duplicateParkingNumbers || duplicateIds)
            {
                return (
                    400,
                    "BuildingParking.Conflict");
            }

            int resultCode = await _repository.BulkSaveAsync(
                request,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "BulkSave"));
        }

        public async Task<(
            int ResultCode,
            string MessageKey)> DeleteAsync(
            long buildingId,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
            {
                return (
                    400,
                    "BuildingParking.InvalidUserId");
            }

            if (buildingId <= 0)
            {
                return (
                    400,
                    "BuildingParking.InvalidData");
            }

            int resultCode = await _repository.DeleteAsync(
                buildingId,
                userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "DeleteByBuilding"));
        }
        public async Task<(int ResultCode, string MessageKey, object? Data)> DeleteByFloorAsync(
    long buildingFloorId,
    long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingParking.InvalidUserId", null);

            if (buildingFloorId <= 0)
                return (400, "BuildingParking.InvalidData", null);

            var result = await _repository.DeleteByFloorAsync(
                buildingFloorId,
                userId.Value);

            
            object? data = result.ResultCode == 200
                ? new { DeletedCount = result.DeletedCount }
                : null;

            return (result.ResultCode, GetMessageKey(result.ResultCode, "DeleteByFloor"), data);
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteByIdAsync(
            long buildingParkingId,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingParking.InvalidUserId");

            if (buildingParkingId <= 0)
                return (400, "BuildingParking.InvalidData");

            var resultCode = await _repository.DeleteByIdAsync(
                buildingParkingId,
                userId.Value);

            return (resultCode, GetMessageKey(resultCode, "DeleteByFloor"));
        }
    }
}