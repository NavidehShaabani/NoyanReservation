using System.Data;
using Dapper;
using TowerApi.Models.UnitParking;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.UnitParking
{
    public class UnitParkingRepository : IUnitParkingRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UnitParkingRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            UnitParkingGetRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitId", request.UnitId, DbType.Int64);
            parameters.Add("@BuildingParkingId", request.BuildingParkingId, DbType.Int64);
            parameters.Add("@AllocationType", request.AllocationType, DbType.Int32);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@IncludeDeleted", request.IncludeDeleted, DbType.Boolean);

            var result = await connection.QueryAsync(
                "dbo.UnitParking_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (200, result.ToList());
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(long id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UnitParkingId", id, DbType.Int64);

            var result = await connection.QueryFirstOrDefaultAsync(
                "dbo.UnitParking_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result == null
                ? (404, null)
                : (200, result);
        }

        public async Task<(int ResultCode, List<dynamic> Data)> GetByUnitIdAsync(
            long unitId,
            UnitParkingGetByUnitIdRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitId", unitId, DbType.Int64);
            parameters.Add("@OnlyActive", request.OnlyActive, DbType.Boolean);
            parameters.Add("@IncludeDeleted", request.IncludeDeleted, DbType.Boolean);

            var result = await connection.QueryAsync(
                "dbo.UnitParking_GetByUnitId",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (200, result.ToList());
        }

        public async Task<(int ResultCode, object? Data)> InsertAsync(
            UnitParkingInsertRequest request,
            int currentUserId)
         {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitId", request.UnitId, DbType.Int64);
            parameters.Add("@BuildingParkingId", request.BuildingParkingId, DbType.Int64);
            parameters.Add("@AllocationType", request.AllocationType, DbType.Int32);
            parameters.Add("@RentalSource", request.RentalSource, DbType.Int32);
            parameters.Add("@RentalUnitId", request.RentalUnitId, DbType.Int64);
            parameters.Add("@AllocationDescription", request.AllocationDescription,
                DbType.String, size: 1000);
            parameters.Add("@StartDate", request.StartDate, DbType.DateTime);
            parameters.Add("@EndDate", request.EndDate, DbType.DateTime);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.UnitParking_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<(int ResultCode, object? Data)> UpdateAsync(
            long id,
            UnitParkingUpdateRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitParkingId", id, DbType.Int64);
            parameters.Add("@UnitId", request.UnitId, DbType.Int64);
            parameters.Add("@BuildingParkingId", request.BuildingParkingId, DbType.Int64);
            parameters.Add("@AllocationType", request.AllocationType, DbType.Int32);
            parameters.Add("@RentalSource", request.RentalSource, DbType.Int32);
            parameters.Add("@RentalUnitId", request.RentalUnitId, DbType.Int64);
            parameters.Add("@AllocationDescription", request.AllocationDescription,
                DbType.String, size: 1000);
            parameters.Add("@StartDate", request.StartDate, DbType.DateTime);
            parameters.Add("@EndDate", request.EndDate, DbType.DateTime);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.UnitParking_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<int> BulkSaveAsync(
            UnitParkingBulkSaveRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            table.Columns.Add("UnitParkingId", typeof(long));
            table.Columns.Add("UnitId", typeof(long));
            table.Columns.Add("BuildingParkingId", typeof(long));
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
                    item.UnitParkingId,
                    item.UnitId,
                    item.BuildingParkingId,
                    item.AllocationType,
                    item.RentalSource.HasValue
                        ? (object)item.RentalSource.Value
                        : DBNull.Value,
                    item.RentalUnitId.HasValue
                        ? (object)item.RentalUnitId.Value
                        : DBNull.Value,
                    item.AllocationDescription != null
                        ? (object)item.AllocationDescription
                        : DBNull.Value,
                    item.StartDate,
                    item.EndDate.HasValue
                        ? (object)item.EndDate.Value
                        : DBNull.Value,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter("dbo.UnitParkingBulkSaveType"));

            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitParking_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(long id, int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitParkingId", id, DbType.Int64);
            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitParking_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}