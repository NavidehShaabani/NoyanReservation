using System.Data;
using Dapper;
using TowerApi.Models.BuildingParkings;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingParkings
{
    public class BuildingParkingRepository : IBuildingParkingRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingParkingRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, object? Data)> GetAsync(
            BuildingParkingGetRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@IncludeDeleted", request.IncludeDeleted);

            var data = await connection.QueryAsync(
                "dbo.BuildingParkings_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (200, data.ToList());
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingParkingId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingParkingId", buildingParkingId);

            var data = await connection.QueryAsync(
                "dbo.BuildingParkings_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            var result = data.FirstOrDefault();

            return result == null
                ? (404, null)
                : (200, result);
        }

        public async Task<(int ResultCode, object? Data)> InsertAsync(
            BuildingParkingInsertRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId);
            parameters.Add("@ParkingNumber", request.ParkingNumber);
            parameters.Add("@ParkingDescription", request.ParkingDescription);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CurrentUserId", userId);

            parameters.Add(
                "@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add(
                "@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            var data = await connection.QueryAsync(
                "dbo.BuildingParkings_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            int resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data.FirstOrDefault());
        }

        public async Task<(int ResultCode, object? Data)> UpdateAsync(
            long buildingParkingId,
            BuildingParkingUpdateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingParkingId", buildingParkingId);
            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId);
            parameters.Add("@ParkingNumber", request.ParkingNumber);
            parameters.Add("@ParkingDescription", request.ParkingDescription);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CurrentUserId", userId);

            parameters.Add(
                "@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add(
                "@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            var data = await connection.QueryAsync(
                "dbo.BuildingParkings_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            int resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data.FirstOrDefault());
        }

        public async Task<int> BulkSaveAsync(
            BuildingParkingBulkSaveRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            table.Columns.Add("BuildingParkingId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));

            var floorColumn = table.Columns.Add(
                "BuildingFloorId",
                typeof(long));
            floorColumn.AllowDBNull = true;

            table.Columns.Add("ParkingNumber", typeof(string));

            var descriptionColumn = table.Columns.Add(
                "ParkingDescription",
                typeof(string));
            descriptionColumn.AllowDBNull = true;

            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.BuildingParkingId,
                    item.BuildingId,
                    item.BuildingFloorId.HasValue
                        ? (object)item.BuildingFloorId.Value
                        : DBNull.Value,
                    item.ParkingNumber,
                    item.ParkingDescription != null
                        ? (object)item.ParkingDescription
                        : DBNull.Value,
                    item.IsActive);
            }

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter(
                    "dbo.BuildingParkingBulkSaveType"));

            parameters.Add("@CurrentUserId", userId);

            parameters.Add(
                "@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add(
                "@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.QueryAsync(
                "dbo.BuildingParkings_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(
            long buildingId,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", buildingId);
            parameters.Add("@CurrentUserId", userId);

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
                "dbo.BuildingParkings_Delete",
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

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.BuildingParkings_DeleteByFloor",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            int deletedCount = 0;

            if (data != null)
                deletedCount = (int)data.DeletedCount;

            return (resultCode, deletedCount);
        }

        public async Task<int> DeleteByIdAsync(
            long buildingParkingId,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingParkingId", buildingParkingId);
            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingParkings_DeleteById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}