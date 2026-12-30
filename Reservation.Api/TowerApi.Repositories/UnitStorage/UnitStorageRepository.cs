using System.Data;
using Dapper;
using TowerApi.Models.UnitStorage;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.UnitStorage
{
    public class UnitStorageRepository : IUnitStorageRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UnitStorageRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<dynamic>> GetAsync(UnitStorageGetRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UnitId", request.UnitId);
            parameters.Add("@BuildingStorageId", request.BuildingStorageId);
            parameters.Add("@AllocationType", request.AllocationType);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@IncludeDeleted", request.IncludeDeleted);

            var result = await connection.QueryAsync(
                "dbo.UnitStorage_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(long id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UnitStorageId", id);

            var result = await connection.QueryFirstOrDefaultAsync(
                "dbo.UnitStorage_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result == null
                ? (404, null)
                : (200, (object)result);
        }

        public async Task<List<dynamic>> GetByUnitIdAsync(
            long unitId,
            UnitStorageGetByUnitIdRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UnitId", unitId);
            parameters.Add("@OnlyActive", request.OnlyActive);
            parameters.Add("@IncludeDeleted", request.IncludeDeleted);

            var result = await connection.QueryAsync(
                "dbo.UnitStorage_GetByUnitId",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }

        public async Task<(int ResultCode, object? Data)> InsertAsync(
            UnitStorageInsertRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UnitId", request.UnitId);
            parameters.Add("@BuildingStorageId", request.BuildingStorageId);
            parameters.Add("@AllocationType", request.AllocationType);
            parameters.Add("@RentalSource", request.RentalSource);
            parameters.Add("@RentalUnitId", request.RentalUnitId);
            parameters.Add("@AllocationDescription", request.AllocationDescription);
            parameters.Add("@StartDate", request.StartDate);
            parameters.Add("@EndDate", request.EndDate);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.UnitStorage_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<(int ResultCode, object? Data)> UpdateAsync(
            long id,
            UnitStorageUpdateRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UnitStorageId", id);
            parameters.Add("@UnitId", request.UnitId);
            parameters.Add("@BuildingStorageId", request.BuildingStorageId);
            parameters.Add("@AllocationType", request.AllocationType);
            parameters.Add("@RentalSource", request.RentalSource);
            parameters.Add("@RentalUnitId", request.RentalUnitId);
            parameters.Add("@AllocationDescription", request.AllocationDescription);
            parameters.Add("@StartDate", request.StartDate);
            parameters.Add("@EndDate", request.EndDate);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.UnitStorage_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<int> BulkSaveAsync(
            UnitStorageBulkSaveRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            table.Columns.Add("UnitStorageId", typeof(long));
            table.Columns.Add("UnitId", typeof(long));
            table.Columns.Add("BuildingStorageId", typeof(long));
            table.Columns.Add("AllocationType", typeof(int));
            table.Columns.Add("RentalSource", typeof(int));
            table.Columns.Add("RentalUnitId", typeof(long));
            table.Columns.Add("AllocationDescription", typeof(string));
            table.Columns.Add("StartDate", typeof(DateTime));
            table.Columns.Add("EndDate", typeof(DateTime));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.UnitStorageId,
                    item.UnitId,
                    item.BuildingStorageId,
                    item.AllocationType,
                    (object?)item.RentalSource ?? DBNull.Value,
                    (object?)item.RentalUnitId ?? DBNull.Value,
                    (object?)item.AllocationDescription ?? DBNull.Value,
                    item.StartDate,
                    (object?)item.EndDate ?? DBNull.Value,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@Items", table.AsTableValuedParameter(
                "dbo.UnitStorageBulkSaveType"));
            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitStorage_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(long id, int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UnitStorageId", id);
            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitStorage_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}