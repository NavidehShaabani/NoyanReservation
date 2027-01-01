using System.Data;
using Dapper;
using TowerApi.Models.BuildingStorages;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingStorages
{
    public class BuildingStorageRepository : IBuildingStorageRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingStorageRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            BuildingStorageGetRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@IncludeDeleted", request.IncludeDeleted, DbType.Boolean);

            var result = await connection.QueryAsync(
                "dbo.BuildingStorages_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (200, result.ToList());
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(long id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingStorageId", id, DbType.Int64);

            var result = await connection.QueryFirstOrDefaultAsync(
                "dbo.BuildingStorages_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (result == null)
                return (404, null);

            return (200, result);
        }

        public async Task<(int ResultCode, object? Data)> InsertAsync(
            BuildingStorageInsertRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@StorageNumber", request.StorageNumber, DbType.String, size: 50);
            parameters.Add("@StorageArea", request.StorageArea, DbType.Decimal);
            parameters.Add("@StorageDescription", request.StorageDescription, DbType.String, size: 500);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.BuildingStorages_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<(int ResultCode, object? Data)> UpdateAsync(
            long id,
            BuildingStorageUpdateRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingStorageId", id, DbType.Int64);
            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@StorageNumber", request.StorageNumber, DbType.String, size: 50);
            parameters.Add("@StorageArea", request.StorageArea, DbType.Decimal);
            parameters.Add("@StorageDescription", request.StorageDescription, DbType.String, size: 500);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.BuildingStorages_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<int> BulkSaveAsync(
            BuildingStorageBulkSaveRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            table.Columns.Add("BuildingStorageId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("BuildingFloorId", typeof(long));
            table.Columns.Add("StorageNumber", typeof(string));
            table.Columns.Add("StorageArea", typeof(decimal));
            table.Columns.Add("StorageDescription", typeof(string));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.BuildingStorageId,
                    item.BuildingId,
                    item.BuildingFloorId.HasValue
                        ? (object)item.BuildingFloorId.Value
                        : DBNull.Value,
                    item.StorageNumber,
                    item.StorageArea.HasValue
                        ? (object)item.StorageArea.Value
                        : DBNull.Value,
                    item.StorageDescription != null
                        ? (object)item.StorageDescription
                        : DBNull.Value,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();

            parameters.Add("@Items", table.AsTableValuedParameter(
                "dbo.BuildingStorageBulkSaveType"));

            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            // پروسیجر ممکن است ResultSet برگرداند؛ باید مصرف شود
            // تا Output Parameters قابل خواندن باشند.
            using var multi = await connection.QueryMultipleAsync(
                "dbo.BuildingStorages_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            await multi.ReadAsync();

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(long buildingid, int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", buildingid, DbType.Int64);
            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStorages_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
        public async Task<(int ResultCode, int DeletedCount)> DeleteByFloorAsync(
                        long buildingFloorId,
                        int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorId", buildingFloorId);
            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add(
                "@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add(
                "@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.BuildingStorages_DeleteByFloor",
                parameters,
                commandType: CommandType.StoredProcedure);

            int resultCode = parameters.Get<int>("@ResultCode");

            int deletedCount = 0;

            if (result != null)
            {
                deletedCount = Convert.ToInt32(result.DeletedCount);
            }

            return (resultCode, deletedCount);
        }

        public async Task<int> DeleteByIdAsync(
            long buildingStorageId,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingStorageId", buildingStorageId);
            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add(
                "@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add(
                "@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStorages_DeleteById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}