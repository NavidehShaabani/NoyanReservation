using System.Data;
using Dapper;
using TowerApi.Models.Unit;
using TowerApi.Repositories.DataBase;


namespace TowerApi.Repositories.Unit
{
    public class UnitRepository : IUnitRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UnitRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private static DynamicParameters CreateOutputParameters()
        {
            var parameters = new DynamicParameters();

            parameters.Add("@ResultCode", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            parameters.Add("@ResultMessage", dbType: DbType.String,
                size: 500, direction: ParameterDirection.Output);

            return parameters;
        }

        private static int GetResultCode(DynamicParameters parameters)
        {
            return parameters.Get<int>("@ResultCode");
        }

        public async Task<(int ResultCode, List<dynamic> Data)> GetAsync(
            UnitQueryRequest request)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@FloorNumber", request.FloorNumber, DbType.Int32);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@UnitNumber", request.UnitNumber, DbType.String, size: 100);

            var rows = await connection.QueryAsync(
                "dbo.Units_Get",
                parameters,
                commandType: CommandType.StoredProcedure);

            var data = rows.Cast<dynamic>().ToList();
            return (GetResultCode(parameters), data);
        }

        public async Task<(int ResultCode, object? Data)> GetByIdAsync(long unitId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();
            parameters.Add("@UnitId", unitId, DbType.Int64);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.Units_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (GetResultCode(parameters), data);
        }

        public async Task<(int ResultCode, object? Data)> InsertAsync(
            UnitInsertRequest request, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@BuildingId", request.BuildingId, DbType.Int64);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@UnitNumber", request.UnitNumber, DbType.String, size: 100);
            parameters.Add("@Area", request.Area, DbType.Decimal, precision: 10, scale: 2);
            parameters.Add("@Bedrooms", request.Bedrooms, DbType.Byte);
            parameters.Add("@UnitDescription", request.UnitDescription,
                DbType.String, size: 2000);
            parameters.Add("@UserId", userId, DbType.Int32);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.Units_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (GetResultCode(parameters), data);
        }

        public async Task<(int ResultCode, object? Data)> UpdateAsync(
            long unitId, UnitUpdateRequest request, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@UnitId", unitId, DbType.Int64);
            parameters.Add("@BuildingFloorId", request.BuildingFloorId, DbType.Int64);
            parameters.Add("@UnitNumber", request.UnitNumber, DbType.String, size: 100);
            parameters.Add("@Area", request.Area, DbType.Decimal, precision: 10, scale: 2);
            parameters.Add("@Bedrooms", request.Bedrooms, DbType.Byte);
            parameters.Add("@UnitDescription", request.UnitDescription,
                DbType.String, size: 2000);
            parameters.Add("@UserId", userId, DbType.Int32);

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.Units_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return (GetResultCode(parameters), data);
        }

        public async Task<(int ResultCode, List<dynamic> Data)> BulkSaveAsync(
            UnitBulkSaveRequest request, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var table = CreateBulkSaveTable(request.Items);

            var parameters = CreateOutputParameters();
            parameters.Add("@Items", table.AsTableValuedParameter("dbo.UnitBulkSaveType"));
            parameters.Add("@UserId", userId, DbType.Int32);

            var rows = await connection.QueryAsync(
                "dbo.Units_BulkSave",
                parameters,
                commandType: CommandType.StoredProcedure);

            var data = rows.Cast<dynamic>().ToList();

            return (GetResultCode(parameters), data);
        }

        private static DataTable CreateBulkSaveTable(
            IEnumerable<UnitBulkSaveItem> items)
        {
            var table = new DataTable();

            // ترتیب و نوع ستون‌ها باید دقیقاً با dbo.UnitBulkSaveType
            // در SQL Server یکسان باشد.
            table.Columns.Add("UnitId", typeof(long));
            table.Columns.Add("BuildingId", typeof(long));
            table.Columns.Add("BuildingFloorId", typeof(long));
            table.Columns.Add("UnitNumber", typeof(string));
            table.Columns.Add("Area", typeof(decimal));
            table.Columns.Add("Bedrooms", typeof(byte));
            table.Columns.Add("UnitDescription", typeof(string));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var item in items)
            {
                table.Rows.Add(
                    item.UnitId,
                    item.BuildingId,
                    item.BuildingFloorId.HasValue
                        ? item.BuildingFloorId.Value
                        : DBNull.Value,
                    item.UnitNumber,
                    item.Area.HasValue ? item.Area.Value : DBNull.Value,
                    item.Bedrooms.HasValue ? item.Bedrooms.Value : DBNull.Value,
                    item.UnitDescription ?? (object)DBNull.Value,
                    item.IsActive
                );
            }

            return table;
        }

        public async Task<int> SetActiveAsync(
            long unitId, bool isActive, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@UnitId", unitId, DbType.Int64);
            parameters.Add("@IsActive", isActive, DbType.Boolean);
            parameters.Add("@UserId", userId, DbType.Int32);

            await connection.ExecuteAsync(
                "dbo.Units_SetActive",
                parameters,
                commandType: CommandType.StoredProcedure);

            return GetResultCode(parameters);
        }

        public async Task<int> DeleteAsync(long unitId, int userId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = CreateOutputParameters();

            parameters.Add("@UnitId", unitId, DbType.Int64);
            parameters.Add("@UserId", userId, DbType.Int32);

            await connection.ExecuteAsync(
                "dbo.Units_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return GetResultCode(parameters);
        }
    }
}