using System.Data;
using Dapper;

using TowerApi.Models.BuildingConfigurations;
using TowerApi.Repositories.DataBase;

namespace TowerApi.Repositories.BuildingConfigurations
{
    public class BuildingConfigurationRepository
        : IBuildingConfigurationRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BuildingConfigurationRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<(int ResultCode, BuildingConfigurationViewModel? Data)> AddAsync(
            BuildingConfigurationCreateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@BasementFloorCount", request.BasementFloorCount);
            parameters.Add("@GroundFloorCount", request.GroundFloorCount);
            parameters.Add("@AboveGroundFloorCount", request.AboveGroundFloorCount);
            parameters.Add("@StaircaseCount", request.StaircaseCount);
            parameters.Add("@ElevatorCount", request.ElevatorCount);
            parameters.Add("@DefaultUnitsPerFloor", request.DefaultUnitsPerFloor);
            parameters.Add("@FloorNamingType", request.FloorNamingType);
            parameters.Add("@FloorNumberStart", request.FloorNumberStart);
            parameters.Add("@UnitNamingType", request.UnitNamingType);
            parameters.Add("@UnitNumberPattern", request.UnitNumberPattern);
            parameters.Add("@UnitLetterStart", request.UnitLetterStart);
            parameters.Add("@UnitLetterEnd", request.UnitLetterEnd);
            parameters.Add("@IsUnitNumberUnique", request.IsUnitNumberUnique);
            parameters.Add("@ResetUnitNumberPerFloor", request.ResetUnitNumberPerFloor);
            parameters.Add("@AllowExceedFloorCapacity", request.AllowExceedFloorCapacity);
            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingConfigurations_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            // این پروسیجر هیچ SELECT یا خروجی شناسه‌ای ندارد.
            return (resultCode, null);
        }

        public async Task<int> EditAsync(
            long id,
            BuildingConfigurationUpdateRequest request,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingConfigurationId", id);
            parameters.Add("@BasementFloorCount", request.BasementFloorCount);
            parameters.Add("@GroundFloorCount", request.GroundFloorCount);
            parameters.Add("@AboveGroundFloorCount", request.AboveGroundFloorCount);
            parameters.Add("@StaircaseCount", request.StaircaseCount);
            parameters.Add("@ElevatorCount", request.ElevatorCount);
            parameters.Add("@DefaultUnitsPerFloor", request.DefaultUnitsPerFloor);
            parameters.Add("@FloorNamingType", request.FloorNamingType);
            parameters.Add("@FloorNumberStart", request.FloorNumberStart);
            parameters.Add("@UnitNamingType", request.UnitNamingType);
            parameters.Add("@UnitNumberPattern", request.UnitNumberPattern);
            parameters.Add("@UnitLetterStart", request.UnitLetterStart);
            parameters.Add("@UnitLetterEnd", request.UnitLetterEnd);
            parameters.Add("@IsUnitNumberUnique", request.IsUnitNumberUnique);
            parameters.Add("@ResetUnitNumberPerFloor", request.ResetUnitNumberPerFloor);
            parameters.Add("@AllowExceedFloorCapacity", request.AllowExceedFloorCapacity);
            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingConfigurations_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<int> DeleteAsync(
            long id,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingConfigurationId", id);
            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingConfigurations_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@ResultCode");
        }

        public async Task<(int ResultCode, BuildingConfigurationViewModel? Data)> GetByIdAsync(
            long id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingConfigurationId", id);

            AddOutputParameters(parameters);

            var data = await connection.QueryFirstOrDefaultAsync<BuildingConfigurationViewModel>(
                "dbo.BuildingConfigurations_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, data);
        }

        public async Task<(int ResultCode, List<BuildingConfigurationViewModel> Data)> GetListAsync(
            BuildingConfigurationQueryRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@BuildingId", request.BuildingId);
            parameters.Add("@IsActive", request.IsActive);

            AddOutputParameters(parameters);

            var rows = await connection.QueryAsync<BuildingConfigurationViewModel>(
                "dbo.BuildingConfigurations_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            var resultCode = parameters.Get<int>("@ResultCode");

            return (resultCode, rows.ToList());
        }

        public async Task<int> BulkSaveAsync(
            IEnumerable<BuildingConfigurationBulkItem> items,
            int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = CreateBulkTable(items);

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Items",
                table.AsTableValuedParameter(
                    "dbo.BuildingConfigurationBulkSaveType"));

            parameters.Add("@UserId", userId);

            AddOutputParameters(parameters);

            await connection.ExecuteAsync(
                "dbo.BuildingConfigurations_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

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
            IEnumerable<BuildingConfigurationBulkItem> items)
        {
            var table = new DataTable();

            // ترتیب ستون‌ها باید دقیقاً با تعریف SQL Type یکسان باشد.
            table.Columns.Add("BuildingConfigurationId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("BasementFloorCount", typeof(int));
            table.Columns.Add("GroundFloorCount", typeof(int));
            table.Columns.Add("AboveGroundFloorCount", typeof(int));
            table.Columns.Add("StaircaseCount", typeof(int));
            table.Columns.Add("ElevatorCount", typeof(int));
            table.Columns.Add("DefaultUnitsPerFloor", typeof(int));
            table.Columns.Add("FloorNamingType", typeof(int));
            table.Columns.Add("FloorNumberStart", typeof(int));
            table.Columns.Add("UnitNamingType", typeof(int));
            table.Columns.Add("UnitNumberPattern", typeof(int));
            table.Columns.Add("UnitLetterStart", typeof(string));
            table.Columns.Add("UnitLetterEnd", typeof(string));
            table.Columns.Add("IsUnitNumberUnique", typeof(bool));
            table.Columns.Add("ResetUnitNumberPerFloor", typeof(bool));
            table.Columns.Add("AllowExceedFloorCapacity", typeof(bool));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in items)
            {
                table.Rows.Add(
                    item.BuildingConfigurationId ?? 0,
                    item.BuildingId,
                    item.BasementFloorCount,
                    item.GroundFloorCount,
                    item.AboveGroundFloorCount,
                    item.StaircaseCount,
                    item.ElevatorCount,
                    item.DefaultUnitsPerFloor,
                    item.FloorNamingType,
                    item.FloorNumberStart,
                    item.UnitNamingType,
                    item.UnitNumberPattern,
                    item.UnitLetterStart is null
                        ? DBNull.Value
                        : item.UnitLetterStart,
                    item.UnitLetterEnd is null
                        ? DBNull.Value
                        : item.UnitLetterEnd,
                    item.IsUnitNumberUnique,
                    item.ResetUnitNumberPerFloor,
                    item.AllowExceedFloorCapacity,
                    item.IsActive);
            }

            return table;
        }
    }
}