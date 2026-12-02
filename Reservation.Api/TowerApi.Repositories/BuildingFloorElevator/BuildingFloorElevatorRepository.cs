using System.Data;
using Dapper;
using TowerApi.Models.BuildingFloorElevator;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingFloorElevator
{
    public class BuildingFloorElevatorRepository
       : IBuildingFloorElevatorRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingFloorElevatorRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            BuildingFloorElevatorGetRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId);
            parameters.Add("@BuildingElevatorId", request.BuildingElevatorId);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@PageNumber", request.PageNumber);
            parameters.Add("@PageSize", request.PageSize);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            var data = (await connection.QueryAsync<dynamic>(
                "dbo.BuildingFloorElevators_Get",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            return (
                parameters.Get<int>("@ResultCode"),
                data
            );
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingFloorElevatorId,
            long buildingId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorElevatorId",
                buildingFloorElevatorId);

            parameters.Add("@BuildingId", buildingId);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.BuildingFloorElevators_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                parameters.Get<int>("@ResultCode"),
                data
            );
        }

        public async Task<int> InsertAsync(
            BuildingFloorElevatorInsertRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId);
            parameters.Add("@BuildingElevatorId", request.BuildingElevatorId);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@UserId", userId);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorElevators_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> UpdateAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorUpdateRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorElevatorId",
                buildingFloorElevatorId);

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId);
            parameters.Add("@BuildingElevatorId", request.BuildingElevatorId);
            parameters.Add("@IsActive", request.IsActive);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorElevators_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> BulkSaveAsync(
            BuildingFloorElevatorBulkSaveRequest request,
            int currentUserId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            // فرضی: ترتیب و نوع ستون‌ها باید با CREATE TYPE واقعی تطبیق داده شود.
            table.Columns.Add("BuildingFloorElevatorId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("BuildingFloorId", typeof(long));
            table.Columns.Add("BuildingElevatorId", typeof(long));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.BuildingFloorElevatorId.HasValue
                        ? (object)item.BuildingFloorElevatorId.Value
                        : DBNull.Value,
                    item.BuildingId,
                    item.BuildingFloorId,
                    item.BuildingElevatorId,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter(
                    "dbo.BuildingFloorElevatorBulkSaveType"));

            parameters.Add("@CurrentUserId", currentUserId);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorElevators_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> SetActiveAsync(
            long buildingFloorElevatorId,
            BuildingFloorElevatorSetActiveRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorElevatorId",
                buildingFloorElevatorId);

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@IsActive", request.IsActive);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorElevators_Active",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(
            long buildingFloorElevatorId,
            long buildingId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorElevatorId",
                buildingFloorElevatorId);

            parameters.Add("@BuildingId", buildingId);

            parameters.Add("@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingFloorElevators_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}
