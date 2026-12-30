using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerApi.Models.UnitStorage;
using TowerApi.Services;
using TowerApi.Services.ApiResponses;
using TowerApi.Services.Helper;
using TowerApi.Services.UnitStorage;

namespace TowerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UnitStorageController : ControllerBase
    {
        private readonly IUnitStorageService _service;
        private readonly ICurrentUser _currentUser;
        private readonly IApiResponseFactory _responseFactory;

        public UnitStorageController(
            IUnitStorageService service,
            ICurrentUser currentUser,
            IApiResponseFactory responseFactory)
        {
            _service = service;
            _currentUser = currentUser;
            _responseFactory = responseFactory;
        }

        private IActionResult CreateResponse(
            int resultCode,
            string messageKey,
            object? data = null)
        {
            var statusCode =
                ApiResponseMessageMapper.GetHttpStatusCode(resultCode);

            if (statusCode >= 200 && statusCode < 300)
            {
                return StatusCode(
                    statusCode,
                    _responseFactory.Success(resultCode, messageKey, data));
            }

            return StatusCode(
                statusCode,
                _responseFactory.Error(resultCode, messageKey));
        }

        // GET: api/UnitStorage
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] UnitStorageGetRequest request)
        {
            var result = await _service.GetAsync(request);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        // GET: api/UnitStorage/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _service.GetByIdAsync(id);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        // GET: api/UnitStorage/by-unit/10
        [HttpGet("by-unit/{unitId:long}")]
        public async Task<IActionResult> GetByUnitId(
            long unitId,
            [FromQuery] UnitStorageGetByUnitIdRequest request)
        {
            var result = await _service.GetByUnitIdAsync(unitId, request);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        // POST: api/UnitStorage
        [HttpPost]
        public async Task<IActionResult> Insert(
            [FromBody] UnitStorageInsertRequest request)
        {
            var result = await _service.InsertAsync(
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        // PUT: api/UnitStorage/5
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] UnitStorageUpdateRequest request)
        {
            var result = await _service.UpdateAsync(
                id,
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        // POST: api/UnitStorage/bulk
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkSave(
            [FromBody] UnitStorageBulkSaveRequest request)
        {
            var result = await _service.BulkSaveAsync(
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        // DELETE: api/UnitStorage/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _service.DeleteAsync(
                id,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }
    }
}