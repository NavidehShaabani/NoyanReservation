using System.Data;
using Dapper;
using TowerApi.Models.BuildingElevators;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingElevators
{

    public class BuildingElevatorRepository : IBuildingElevatorRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingElevatorRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private static DynamicParameters CreateOutputParameters()
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            return parameters;
        }

        private static int GetResultCode(DynamicParameters parameters)
        {
            return parameters.Get<int>("@ResultCode");
        }

        public async Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            BuildingElevatorQueryRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@Search", request.Search, DbType.String, size: 200);
            parameters.Add("@ElevatorType", request.ElevatorType, DbType.Int32);
            parameters.Add("@IsService", request.IsService, DbType.Boolean);
            parameters.Add("@IsEmergency", request.IsEmergency, DbType.Boolean);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@IncludeDeleted", request.IncludeDeleted, DbType.Boolean);
            parameters.Add("@PageNumber", request.PageNumber, DbType.Int32);
            parameters.Add("@PageSize", request.PageSize, DbType.Int32);

            var rows = await connection.QueryAsync(
                "dbo.BuildingElevators_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                GetResultCode(parameters),
                rows.Cast<dynamic>().ToList()
            );
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(
            long buildingElevatorId, long buildingId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingElevatorId", buildingElevatorId, DbType.Int64);
            parameters.Add("@BuildingId", buildingId, DbType.Int64);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.BuildingElevators_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (GetResultCode(parameters), data);
        }

        public async Task<int> InsertAsync(
            BuildingElevatorInsertRequest request, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@ElevatorCode", request.ElevatorCode,
                DbType.String, size: 60);
            parameters.Add("@ElevatorName", request.ElevatorName,
                DbType.String, size: 200);
            parameters.Add("@ElevatorNameEn", request.ElevatorNameEn,
                DbType.String, size: 200);
            parameters.Add("@ElevatorType", request.ElevatorType, DbType.Int32);
            parameters.Add("@Capacity", request.Capacity, DbType.Int32);
            parameters.Add("@MaxWeight", request.MaxWeight,
                DbType.Decimal, precision: 10, scale: 2);
            parameters.Add("@IsService", request.IsService, DbType.Boolean);
            parameters.Add("@IsEmergency", request.IsEmergency, DbType.Boolean);
            parameters.Add("@Description", request.Description,
                DbType.String, size: 1000);
            parameters.Add("@DisplayOrder", request.DisplayOrder, DbType.Int32);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@UserId", userId, DbType.Int32);

            await connection.ExecuteAsync(
                "dbo.BuildingElevators_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return GetResultCode(parameters);
        }

        public async Task<int> UpdateAsync(
            long buildingElevatorId,
            BuildingElevatorUpdateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingElevatorId", buildingElevatorId, DbType.Int64);
            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@ElevatorCode", request.ElevatorCode,
                DbType.String, size: 60);
            parameters.Add("@ElevatorName", request.ElevatorName,
                DbType.String, size: 200);
            parameters.Add("@ElevatorNameEn", request.ElevatorNameEn,
                DbType.String, size: 200);

            parameters.Add("@ElevatorType", request.ElevatorType, DbType.Int32);

            parameters.Add("@Capacity", request.Capacity, DbType.Int32);
            parameters.Add("@MaxWeight", request.MaxWeight,
                DbType.Decimal, precision: 10, scale: 2);
            parameters.Add("@IsService", request.IsService, DbType.Boolean);
            parameters.Add("@IsEmergency", request.IsEmergency, DbType.Boolean);
            parameters.Add("@Description", request.Description,
                DbType.String, size: 1000);
            parameters.Add("@DisplayOrder", request.DisplayOrder, DbType.Int32);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@UserId", userId, DbType.Int32);

            await connection.ExecuteAsync(
                "dbo.BuildingElevators_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return GetResultCode(parameters);
        }

        public async Task<int> BulkSaveAsync(
            BuildingElevatorBulkSaveRequest request, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = CreateBulkSaveTable(request.Items);

            var parameters = CreateOutputParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter("dbo.BuildingElevatorBulkSaveType"));

            parameters.Add("@CurrentUserId", userId, DbType.Int32);

            await connection.ExecuteAsync(
                "dbo.BuildingElevators_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            return GetResultCode(parameters);
        }

        private static DataTable CreateBulkSaveTable(
            IEnumerable<BuildingElevatorBulkSaveItem> items)
        {
            var table = new DataTable();

            // ترتیب و نوع ستون‌ها باید با تعریف واقعی
            // dbo.BuildingElevatorBulkSaveType تطبیق داده شود.
            table.Columns.Add("BuildingElevatorId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("ElevatorCode", typeof(string));
            table.Columns.Add("ElevatorName", typeof(string));
            table.Columns.Add("ElevatorNameEn", typeof(string));
            table.Columns.Add("ElevatorType", typeof(int));
            table.Columns.Add("Capacity", typeof(int));
            table.Columns.Add("MaxWeight", typeof(decimal));
            table.Columns.Add("IsService", typeof(bool));
            table.Columns.Add("IsEmergency", typeof(bool));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("DisplayOrder", typeof(int));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in items)
            {
                table.Rows.Add(
                    item.BuildingElevatorId.HasValue
                        ? item.BuildingElevatorId.Value
                        : 0L,
                    item.BuildingId,
                    item.ElevatorCode,
                    item.ElevatorName,
                    item.ElevatorNameEn ?? (object)DBNull.Value,
                    item.ElevatorType,
                    item.Capacity.HasValue
                        ? item.Capacity.Value
                        : DBNull.Value,
                    item.MaxWeight.HasValue
                        ? item.MaxWeight.Value
                        : DBNull.Value,
                    item.IsService,
                    item.IsEmergency,
                    item.Description ?? (object)DBNull.Value,
                    item.DisplayOrder,
                    item.IsActive
                );
            }

            return table;
        }

        public async Task<int> SetActiveAsync(
            long buildingElevatorId,
            long buildingId,
            bool isActive,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingElevatorId", buildingElevatorId, DbType.Int64);
            parameters.Add("@BuildingId", buildingId, DbType.Int64);
            parameters.Add("@IsActive", isActive, DbType.Boolean);
            parameters.Add("@UserId", userId, DbType.Int32);

            await connection.ExecuteAsync(
                "dbo.BuildingElevators_Active",
                parameters,
                commandType: CommandType.StoredProcedure);

            return GetResultCode(parameters);
        }

        public async Task<int> DeleteAsync(
            long buildingElevatorId, long buildingId, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingElevatorId", buildingElevatorId, DbType.Int64);
            parameters.Add("@BuildingId", buildingId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int32);

            await connection.ExecuteAsync(
                "dbo.BuildingElevators_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return GetResultCode(parameters);
        }
    }
}
