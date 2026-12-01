
using System.Data;
using Dapper;
using TowerApi.Models.BuildingStaircase;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingStaircase
{
    public class BuildingStaircaseRepository : IBuildingStaircaseRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingStaircaseRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, object? Data)> GetAsync(
            BuildingStaircaseQueryRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@StaircaseType", request.StaircaseType, DbType.Int32);
            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryAsync(
                "dbo.BuildingStaircases_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (parameters.Get<int>("@ResultCode"), data.ToList());
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingStaircaseId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingStaircaseId", buildingStaircaseId, DbType.Int64);
            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.BuildingStaircases_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (parameters.Get<int>("@ResultCode"), data);
        }

        public async Task<int> InsertAsync(
            BuildingStaircaseInsertRequest request, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@StaircaseCode", request.StaircaseCode, DbType.String, size: 60);
            parameters.Add("@StaircaseName", request.StaircaseName, DbType.String, size: 200);
            parameters.Add("@StaircaseNameEn", request.StaircaseNameEn, DbType.String, size: 200);
            parameters.Add("@StaircaseType", request.StaircaseType, DbType.Int32);
            parameters.Add("@IsEmergency", request.IsEmergency, DbType.Boolean);
            parameters.Add("@Description", request.Description, DbType.String, size: 1000);
            parameters.Add("@DisplayOrder", request.DisplayOrder, DbType.Int32);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircases_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> UpdateAsync(
            long buildingStaircaseId,
            BuildingStaircaseUpdateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingStaircaseId", buildingStaircaseId, DbType.Int64);
            parameters.Add("@StaircaseCode", request.StaircaseCode, DbType.String, size: 60);
            parameters.Add("@StaircaseName", request.StaircaseName, DbType.String, size: 200);
            parameters.Add("@StaircaseNameEn", request.StaircaseNameEn, DbType.String, size: 200);
            parameters.Add("@StaircaseType", request.StaircaseType, DbType.Int32);
            parameters.Add("@IsEmergency", request.IsEmergency, DbType.Boolean);
            parameters.Add("@Description", request.Description, DbType.String, size: 1000);
            parameters.Add("@DisplayOrder", request.DisplayOrder, DbType.Int32);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircases_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> BulkSaveAsync(
            BuildingStaircaseBulkSaveRequest request, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = new DataTable();

            // ترتیب و نوع ستون‌ها باید با dbo.BuildingStaircaseBulkSaveType یکسان باشد.
            table.Columns.Add("BuildingStaircaseId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("StaircaseCode", typeof(string));
            table.Columns.Add("StaircaseName", typeof(string));
            table.Columns.Add("StaircaseNameEn", typeof(string));
            table.Columns.Add("StaircaseType", typeof(int));
            table.Columns.Add("IsEmergency", typeof(bool));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("DisplayOrder", typeof(int));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in request.Items)
            {
                table.Rows.Add(
                    item.BuildingStaircaseId,
                    item.BuildingId,
                    item.StaircaseCode,
                    item.StaircaseName,
                    item.StaircaseNameEn is null ? DBNull.Value : item.StaircaseNameEn,
                    item.StaircaseType,
                    item.IsEmergency,
                    item.Description is null ? DBNull.Value : item.Description,
                    item.DisplayOrder,
                    item.IsActive
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@Items", table.AsTableValuedParameter(
                "dbo.BuildingStaircaseBulkSaveType"));
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircases_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> SetActiveAsync(
            long buildingStaircaseId, bool isActive, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingStaircaseId", buildingStaircaseId, DbType.Int64);
            parameters.Add("@IsActive", isActive, DbType.Boolean);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircases_SetActive",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(long buildingStaircaseId, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@BuildingStaircaseId", buildingStaircaseId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);
            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "dbo.BuildingStaircases_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}
