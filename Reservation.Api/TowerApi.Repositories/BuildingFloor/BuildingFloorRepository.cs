using System.Data;
using Dapper;
using TowerApi.Models.BuildingFloor;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingFloor
{
    public class BuildingFloorRepository : IBuildingFloorRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingFloorRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, BuildingFloorViewModel? Data)> AddAsync(
            BuildingFloorCreateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@FloorNumber", request.FloorNumber);
            parameters.Add("@FloorType", request.FloorType);
            parameters.Add("@FloorCode", request.FloorCode);
            parameters.Add("@FloorName", request.FloorName);
            parameters.Add("@FloorNameEn", request.FloorNameEn);
            parameters.Add("@MaxUnits", request.MaxUnits);
            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingFloors_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (parameters.Get<int>("@ResultCode"), null);
        }

        public async Task<int> EditAsync(
            long id,
            BuildingFloorUpdateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorId", id);
            parameters.Add("@FloorType", request.FloorType);
            parameters.Add("@FloorNumber", request.FloorNumber);
            parameters.Add("@FloorCode", request.FloorCode);
            parameters.Add("@FloorName", request.FloorName);
            parameters.Add("@FloorNameEn", request.FloorNameEn);
            parameters.Add("@MaxUnits", request.MaxUnits);
            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingFloors_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(long id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorId", id);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingFloors_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<(int ResultCode, BuildingFloorViewModel? Data)> GetByIdAsync(
            long id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorId", id);

            AddOutputParameters(parameters);

            var data = await connection.QueryFirstOrDefaultAsync<BuildingFloorViewModel>(
                "dbo.BuildingFloors_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (parameters.Get<int>("@ResultCode"), data);
        }

        public async Task<(int ResultCode, List<BuildingFloorViewModel> Data)> GetListAsync(
            BuildingFloorQueryRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@IsActive", request.IsActive);

            AddOutputParameters(parameters);

            var rows = await connection.QueryAsync<BuildingFloorViewModel>(
                "dbo.BuildingFloors_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (
                parameters.Get<int>("@ResultCode"),
                rows.ToList());
        }

        public async Task<int> SetActiveAsync(
            long id,
            bool isActive,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingFloorId", id);
            parameters.Add("@IsActive", isActive);
            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingFloors_SetActive",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> BulkSaveAsync(
            IEnumerable<BuildingFloorBulkItem> items,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = CreateBulkTable(items);

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter("dbo.BuildingFloorBulkSaveType"));

            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);
            try
            {
                await connection.ExecuteAsync(
                    "dbo.BuildingFloors_BulkSave",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {

            }
            return parameters.Get<int>("@ResultCode");
        }

        private static void AddOutputParameters(DynamicParameters parameters)
        {
            parameters.Add(
                "@ResultCode",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add(
                "@ResultMessage",
                dbType: DbType.String,
                size: 500,
                direction: ParameterDirection.Output);
        }

        private static DataTable CreateBulkTable(
            IEnumerable<BuildingFloorBulkItem> items)
        {
            var table = new DataTable();

            // ترتیب ستون‌ها باید دقیقاً با dbo.BuildingFloorBulkSaveType یکسان باشد.
            table.Columns.Add("BuildingFloorId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("FloorNumber", typeof(int));
            table.Columns.Add("FloorType", typeof(int));
            table.Columns.Add("FloorCode", typeof(string));
            table.Columns.Add("FloorName", typeof(string));
            table.Columns.Add("FloorNameEn", typeof(string));
            table.Columns.Add("MaxUnits", typeof(int));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in items)
            {
                table.Rows.Add(
                    item.BuildingFloorId ?? 0,
                    item.BuildingId,
                    item.FloorNumber,
                    item.FloorType,
                    item.FloorCode,
                    item.FloorName,
                    item.FloorNameEn is null
                        ? DBNull.Value
                        : item.FloorNameEn,
                    item.MaxUnits,
                    item.IsActive);
            }

            return table;
        }
        public async Task<int> DeleteByBuildingIdAsync(
            long buildingId,
            bool isAcceptor)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", buildingId, DbType.Int64);
            parameters.Add("@IsAcceptor", isAcceptor, DbType.Boolean);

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
                "dbo.BuildingFloors_DeleteByBuildingId",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }
    }
}
