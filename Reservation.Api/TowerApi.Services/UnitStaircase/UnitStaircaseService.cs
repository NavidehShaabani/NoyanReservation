using TowerApi.Models.UnitStaircase;
using TowerApi.Repositories.UnitStaircase;
using TowerApi.Services.Helper;

namespace TowerApi.Services.UnitStaircase
{
    public class UnitStaircaseService : IUnitStaircaseService
    {
        private readonly IUnitStaircaseRepository _repository;

        public UnitStaircaseService(
            IUnitStaircaseRepository repository)
        {
            _repository = repository;
        }

        private static int? ValidateUserId(long currentUserId)
        {
            if (currentUserId <= 0 || currentUserId > int.MaxValue)
                return null;

            return (int)currentUserId;
        }

        private static string GetMessageKey(int resultCode, string successKey)
        {
            return resultCode switch
            {
                200 or 201 => successKey,
                400 => "UnitStaircase.InvalidData",
                404 => "UnitStaircase.NotFound",
                409 => "UnitStaircase.Conflict",
                _ => ApiResponseMessageMapper.GetMessageKey(resultCode)
            };
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)>
            GetAsync(UnitStaircaseGetRequest request)
        {
            var (resultCode, data) = await _repository.GetAsync(request);

            return (
                resultCode,
                GetMessageKey(resultCode, "UnitStaircase.GetSuccessfully"),
                data
            );
        }

        public async Task<(int ResultCode, string MessageKey, object? Data)>
            GetByIdAsync(long unitStaircaseId)
        {
            if (unitStaircaseId <= 0)
            {
                return (400, "UnitStaircase.InvalidData", null);
            }

            var (resultCode, data) =
                await _repository.GetByIdAsync(unitStaircaseId);

            return (
                resultCode,
                GetMessageKey(resultCode, "UnitStaircase.GetByIdSuccessfully"),
                data
            );
        }

        public async Task<(int ResultCode, string MessageKey)> InsertAsync(
            UnitStaircaseInsertRequest request,
            long currentUserId)
        {
            if (request.UnitId <= 0 ||
                request.BuildingStaircaseId <= 0)
            {
                return (400, "UnitStaircase.InvalidData");
            }

            var userId = ValidateUserId(currentUserId);

            if (userId == null)
            {
                return (400, "UnitStaircase.InvalidUserId");
            }

            var resultCode = await _repository.InsertAsync(
                request.UnitId,
                request.BuildingStaircaseId,
                request.IsPrimary,
                userId);

            return (
                resultCode,
                GetMessageKey(resultCode, "UnitStaircase.InsertSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> UpdateAsync(
            long unitStaircaseId,
            UnitStaircaseUpdateRequest request,
            long currentUserId)
        {
            if (unitStaircaseId <= 0)
            {
                return (400, "UnitStaircase.InvalidData");
            }

            var userId = ValidateUserId(currentUserId);

            if (userId == null)
            {
                return (400, "UnitStaircase.InvalidUserId");
            }

            var resultCode = await _repository.UpdateAsync(
                unitStaircaseId,
                request.IsPrimary,
                request.IsActive,
                userId);

            return (
                resultCode,
                GetMessageKey(resultCode, "UnitStaircase.UpdateSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> BulkSaveAsync(
            UnitStaircaseBulkSaveRequest request,
            long currentUserId)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return (400, "UnitStaircase.EmptyItems");
            }

            if (request.Items.Any(x =>
                x.UnitId <= 0 ||
                x.BuildingFloorId <= 0 ||
                x.BuildingStaircaseId <= 0 ||
                x.UnitStaircaseId < 0))
            {
                return (400, "UnitStaircase.InvalidData");
            }

            var userId = ValidateUserId(currentUserId);

            if (userId == null)
            {
                return (400, "UnitStaircase.InvalidUserId");
            }

            var resultCode = await _repository.BulkSaveAsync(
                request,
                userId);

            return (
                resultCode,
                GetMessageKey(resultCode, "UnitStaircase.BulkSaveSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> SetActiveAsync(
            long unitStaircaseId,
            UnitStaircaseSetActiveRequest request)
        {
            if (unitStaircaseId <= 0)
            {
                return (400, "UnitStaircase.InvalidData");
            }

            var resultCode = await _repository.SetActiveAsync(
                unitStaircaseId,
                request.IsActive);

            return (
                resultCode,
                GetMessageKey(resultCode, "UnitStaircase.ActiveSuccessfully")
            );
        }

        public async Task<(int ResultCode, string MessageKey)> DeleteAsync(
            long unitStaircaseId)
        {
            if (unitStaircaseId <= 0)
            {
                return (400, "UnitStaircase.InvalidData");
            }

            var resultCode = await _repository.DeleteAsync(unitStaircaseId);

            return (
                resultCode,
                GetMessageKey(resultCode, "UnitStaircase.DeleteSuccessfully")
            );
        }
    }
}
