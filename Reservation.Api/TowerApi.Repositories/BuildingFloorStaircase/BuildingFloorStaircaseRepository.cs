using TowerApi.Models.BuildingFloorStaircase;
using TowerApi.Repositories.DataBase;
using System.Data;
using Dapper;

namespace TowerApi.Repositories.BuildingFloorStaircase
{
    public class BuildingFloorStaircaseRepository : IBuildingFloorStaircaseRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingFloorStaircaseRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, object? Data)> GetAsync(
            BuildingFloorStaircaseQueryRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@BuildingStaircaseId", request.BuildingStaircaseId, DbType.Int64);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            var data = await connection.QueryAsync(
                "dbo.BuildingFloorStaircases_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                parameters.Get<int>("@ResultCode"),
                data.ToList()
            );
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingFloorStaircaseId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingFloorStaircaseId",
                buildingFloorStaircaseId,
                DbType.Int64);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.BuildingFloorStaircases_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                parameters.Get<int>("@ResultCode"),
                data
            );
        }

        public async Task<int> InsertAsync(
            BuildingFloorStaircaseInsertRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@BuildingStaircaseId", request.BuildingStaircaseId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int32);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorStaircases_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> UpdateAsync(
            long buildingFloorStaircaseId,
            BuildingFloorStaircaseUpdateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingFloorStaircaseId",
                buildingFloorStaircaseId,
                DbType.Int64);

            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@BuildingStaircaseId", request.BuildingStaircaseId, DbType.Int64);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@UserId", userId, DbType.Int32);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorStaircases_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> BulkSaveAsync(
            BuildingFloorStaircaseBulkSaveRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            // این ستون‌ها باید با تعریف واقعی TVP یکسان باشند.
            table.Columns.Add("BuildingFloorStaircaseId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("BuildingFloorId", typeof(long));
            table.Columns.Add("BuildingStaircaseId", typeof(long));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.BuildingFloorStaircaseId,
                    item.BuildingId,
                    item.BuildingFloorId,
                    item.BuildingStaircaseId,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter(
                    "dbo.BuildingFloorStaircaseBulkSaveType"));

            parameters.Add("@UserId", userId, DbType.Int32);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorStaircases_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> SetActiveAsync(
            long buildingFloorStaircaseId,
            bool isActive)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingFloorStaircaseId",
                buildingFloorStaircaseId,
                DbType.Int64);

            parameters.Add("@IsActive", isActive, DbType.Boolean);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorStaircases_SetActive",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(long buildingFloorStaircaseId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingFloorStaircaseId",
                buildingFloorStaircaseId,
                DbType.Int64);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorStaircases_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}
