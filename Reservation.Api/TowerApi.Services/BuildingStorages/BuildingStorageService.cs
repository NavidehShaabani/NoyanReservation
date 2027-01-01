using TowerApi.Models.BuildingStorages;
using TowerApi.Repositories.BuildingStorages;
using TowerApi.Services.Helper;

namespace TowerApi.Services.BuildingStorages
{
    public class BuildingStorageService : IBuildingStorageService
    {
        private readonly IBuildingStorageRepository _repository;

        public BuildingStorageService(
            IBuildingStorageRepository repository)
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
                200 => $"BuildingStorage.{operation}Successfully",
                400 => "BuildingStorage.InvalidData",
                404 => "BuildingStorage.NotFound",
                409 => "BuildingStorage.Conflict",
                _ => "BuildingStorage.ServerError"
            };
        }

        private static bool IsValidStorageNumber(string? storageNumber)
        {
            return !string.IsNullOrWhiteSpace(storageNumber)
                   && storageNumber.Trim().Length <= 50;
        }

        private static bool IsValidArea(decimal? storageArea)
        {
            return !storageArea.HasValue || storageArea.Value >= 0;
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetAsync(
            BuildingStorageGetRequest request)
        {
            if (request.BuildingId.HasValue && request.BuildingId.Value <= 0)
                return (400, "BuildingStorage.InvalidData", null);

            var result = await _repository.GetAsync(request);

            return (
                result.ResultCode,
                "BuildingStorage.GetSuccessfully",
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> GetByIdAsync(
            long id)
        {
            if (id <= 0)
                return (400, "BuildingStorage.InvalidData", null);

            var result = await _repository.GetByIdAsync(id);

            return (
                result.ResultCode,
                GetMessageKey(result.ResultCode, "GetById"),
                result.Data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)> InsertAsync(
            BuildingStorageInsertRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingStorage.InvalidUserId", null);

            if (request.BuildingId <= 0 ||
                (request.BuildingFloorId.HasValue && request.BuildingFloorId.Value <= 0) ||
                !IsValidStorageNumber(request.StorageNumber) ||
                !IsValidArea(request.StorageArea))
            {
                return (400, "BuildingStorage.InvalidData", null);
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
            BuildingStorageUpdateRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingStorage.InvalidUserId", null);

            if (id <= 0 ||
                request.BuildingId <= 0 ||
                (request.BuildingFloorId.HasValue && request.BuildingFloorId.Value <= 0) ||
                !IsValidStorageNumber(request.StorageNumber) ||
                !IsValidArea(request.StorageArea))
            {
                return (400, "BuildingStorage.InvalidData", null);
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
            BuildingStorageBulkSaveRequest request,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingStorage.InvalidUserId");

            if (request.Items == null || request.Items.Count == 0)
                return (400, "BuildingStorage.EmptyItems");

            foreach (var item in request.Items)
            {
                if (item.BuildingStorageId < 0 ||
                    item.BuildingId <= 0 ||
                    (item.BuildingFloorId.HasValue && item.BuildingFloorId.Value <= 0) ||
                    !IsValidStorageNumber(item.StorageNumber) ||
                    !IsValidArea(item.StorageArea))
                {
                    return (400, "BuildingStorage.InvalidData");
                }
            }

            var duplicateNumbers = request.Items
                .GroupBy(x => new
                {
                    x.BuildingId,
                    StorageNumber = x.StorageNumber.Trim()
                })
                .Any(g => g.Count() > 1);

            var duplicateIds = request.Items
                .Where(x => x.BuildingStorageId > 0)
                .GroupBy(x => x.BuildingStorageId)
                .Any(g => g.Count() > 1);

            if (duplicateNumbers || duplicateIds)
                return (400, "BuildingStorage.InvalidData");

            var resultCode = await _repository.BulkSaveAsync(
                request,
                userId.Value);

            return (
                resultCode,
                resultCode == 200
                    ? "BuildingStorage.BulkSaveSuccessfully"
                    : GetMessageKey(resultCode, "BulkSave")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long buildingid,
            long currentUserId)
        {
            var userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
                return (400, "BuildingStorage.InvalidUserId");

            if (buildingid <= 0)
                return (400, "BuildingStorage.InvalidData");

            var resultCode = await _repository.DeleteAsync(buildingid, userId.Value);

            return (
                resultCode,
                GetMessageKey(resultCode, "DeleteByBuilding")
            );
        }
        public async Task<(int ResultCode, string MessageKey, object? Data)> DeleteByFloorAsync(
                        long buildingFloorId,
                        long currentUserId)
        {
            if (buildingFloorId <= 0)
            {
                return (
                    400,
                    "BuildingStorage.InvalidData",
                    null);
            }

            int? userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
            {
                return (
                    400,
                    "BuildingStorage.InvalidUserId",
                    null);
            }

            var result = await _repository.DeleteByFloorAsync(
                buildingFloorId,
                userId.Value);


            object? data = result.ResultCode == 200
                ? new { DeletedCount = result.DeletedCount }
                : null;

            return (result.ResultCode, GetMessageKey(result.ResultCode, "DeleteByFloor"), data);
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteByIdAsync(
            long buildingStorageId,
            long currentUserId)
        {
            if (buildingStorageId <= 0)
            {
                return (
                    400,
                    "BuildingStorage.InvalidData");
            }

            int? userId = ValidateUserId(currentUserId);

            if (!userId.HasValue)
            {
                return (
                    400,
                    "BuildingStorage.InvalidUserId");
            }

            int resultCode = await _repository.DeleteByIdAsync(
                buildingStorageId,
                userId.Value);


            return (resultCode, GetMessageKey(resultCode, "DeleteByFloor"));
        }
    }
}