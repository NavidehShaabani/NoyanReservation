using System.Data;
using Dapper;
using TowerApi.Models.UnitStaircase;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.UnitStaircase
{
    public class UnitStaircaseRepository : IUnitStaircaseRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UnitStaircaseRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            UnitStaircaseGetRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitId", request.UnitId);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId);
            parameters.Add("@BuildingStaircaseId", request.BuildingStaircaseId);
            parameters.Add("@IsActive", request.IsActive);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = (await connection.QueryAsync<dynamic>(
                "dbo.UnitStaircases_Get",
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(
            long unitStaircaseId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitStaircaseId", unitStaircaseId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.UnitStaircases_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<int> InsertAsync(
            long unitId,
            long buildingStaircaseId,
            bool isPrimary,
            int? userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitId", unitId);
            parameters.Add("@BuildingStaircaseId", buildingStaircaseId);
            parameters.Add("@IsPrimary", isPrimary);
            parameters.Add("@UserId", userId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitStaircases_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> UpdateAsync(
            long unitStaircaseId,
            bool isPrimary,
            bool isActive,
            int? userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitStaircaseId", unitStaircaseId);
            parameters.Add("@IsPrimary", isPrimary);
            parameters.Add("@IsActive", isActive);
            parameters.Add("@UserId", userId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitStaircases_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> BulkSaveAsync(
            UnitStaircaseBulkSaveRequest request,
            int? userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            // ترتیب و نوع ستون‌ها باید با CREATE TYPE واقعی تطبیق داده شود.
            table.Columns.Add("UnitStaircaseId", typeof(long));
            table.Columns.Add("UnitId", typeof(long));
            table.Columns.Add("BuildingFloorId", typeof(long));
            table.Columns.Add("BuildingStaircaseId", typeof(long));
            table.Columns.Add("IsPrimary", typeof(bool));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.UnitStaircaseId,
                    item.UnitId,
                    item.BuildingFloorId,
                    item.BuildingStaircaseId,
                    item.IsPrimary,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter(
                    "dbo.UnitStaircaseBulkSaveType"));

            parameters.Add("@UserId", userId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitStaircases_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> SetActiveAsync(
            long unitStaircaseId,
            bool isActive)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitStaircaseId", unitStaircaseId);
            parameters.Add("@IsActive", isActive);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitStaircases_SetActive",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(long unitStaircaseId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@UnitStaircaseId", unitStaircaseId);

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.UnitStaircases_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}
