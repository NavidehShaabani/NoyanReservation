using System.Data;
using Dapper;
using TowerApi.Models.BuildingStaircaseElevators;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingStaircaseElevators
{
    public class BuildingStaircaseElevatorRepository
        : IBuildingStaircaseElevatorRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingStaircaseElevatorRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, object? Data)> GetAsync(
            BuildingStaircaseElevatorGetRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingStaircaseId", request.BuildingStaircaseId, DbType.Int64);
            parameters.Add("@BuildingElevatorId", request.BuildingElevatorId, DbType.Int64);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@PageNumber", request.PageNumber, DbType.Int32);
            parameters.Add("@PageSize", request.PageSize, DbType.Int32);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            var data = await connection.QueryAsync(
                "dbo.BuildingStaircaseElevators_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                parameters.Get<int>("@ResultCode"),
                data.ToList()
            );
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingStaircaseElevatorId,
            long buildingId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingStaircaseElevatorId",
                buildingStaircaseElevatorId,
                DbType.Int64);

            parameters.Add("@BuildingId", buildingId, DbType.Int64);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.BuildingStaircaseElevators_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                parameters.Get<int>("@ResultCode"),
                data
            );
        }

        public async Task<int> InsertAsync(
            BuildingStaircaseElevatorInsertRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingStaircaseId", request.BuildingStaircaseId, DbType.Int64);
            parameters.Add("@BuildingElevatorId", request.BuildingElevatorId, DbType.Int64);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircaseElevators_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> UpdateAsync(
            long buildingStaircaseElevatorId,
            BuildingStaircaseElevatorUpdateRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingStaircaseElevatorId",
                buildingStaircaseElevatorId,
                DbType.Int64);

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingStaircaseId", request.BuildingStaircaseId, DbType.Int64);
            parameters.Add("@BuildingElevatorId", request.BuildingElevatorId, DbType.Int64);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircaseElevators_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> BulkSaveAsync(
            BuildingStaircaseElevatorBulkSaveRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            // ستون‌ها و ترتیب آن‌ها باید با CREATE TYPE واقعی تطبیق داده شوند.
            table.Columns.Add("BuildingStaircaseElevatorId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("BuildingStaircaseId", typeof(long));
            table.Columns.Add("BuildingElevatorId", typeof(long));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.BuildingStaircaseElevatorId.HasValue
                        ? (object)item.BuildingStaircaseElevatorId.Value
                        : DBNull.Value,
                    item.BuildingId,
                    item.BuildingStaircaseId,
                    item.BuildingElevatorId,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter(
                    "dbo.BuildingStaircaseElevatorBulkSaveType"));

            parameters.Add("@CurrentUserId", currentUserId, DbType.Int32);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircaseElevators_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> SetActiveAsync(
            long buildingStaircaseElevatorId,
            long buildingId,
            bool isActive)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingStaircaseElevatorId",
                buildingStaircaseElevatorId,
                DbType.Int64);

            parameters.Add("@BuildingId", buildingId, DbType.Int64);
            parameters.Add("@IsActive", isActive, DbType.Boolean);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircaseElevators_Active",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(
            long buildingStaircaseElevatorId,
            long buildingId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BuildingStaircaseElevatorId",
                buildingStaircaseElevatorId,
                DbType.Int64);

            parameters.Add("@BuildingId", buildingId, DbType.Int64);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircaseElevators_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}
