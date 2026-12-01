using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerApi.Models.Unit;
using TowerApi.Services;
using TowerApi.Services.ApiResponses;
using TowerApi.Services.Unit;

namespace TowerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UnitsController : ControllerBase
    {
        private readonly IUnitService _service;
        private readonly ICurrentUser _currentUser;
        private readonly IApiResponseFactory _responseFactory;

        public UnitsController(
            IUnitService service,
            ICurrentUser currentUser,
            IApiResponseFactory responseFactory)
        {
            _service = service;
            _currentUser = currentUser;
            _responseFactory = responseFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] UnitQueryRequest request)
        {
            var result = await _service.GetAsync(request);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _service.GetByIdAsync(id);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(
            [FromBody] UnitInsertRequest request)
        {
            var result = await _service.InsertAsync(
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] UnitUpdateRequest request)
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

        [HttpPost("bulk")]
        public async Task<IActionResult> BulkSave(
            [FromBody] UnitBulkSaveRequest request)
        {
            var result = await _service.BulkSaveAsync(
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        [HttpPatch("{id:long}/active")]
        public async Task<IActionResult> SetActive(
            long id,
            [FromBody] UnitSetActiveRequest request)
        {
            var result = await _service.SetActiveAsync(
                id,
                request.IsActive,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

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

        private IActionResult CreateResponse(
            int resultCode,
            string messageKey,
            object? data = null)
        {
            var statusCode = resultCode switch
            {
                200 => StatusCodes.Status200OK,
                201 => StatusCodes.Status201Created,
                400 => StatusCodes.Status400BadRequest,
                401 => StatusCodes.Status401Unauthorized,
                403 => StatusCodes.Status403Forbidden,
                404 => StatusCodes.Status404NotFound,
                409 => StatusCodes.Status409Conflict,
                422 => StatusCodes.Status422UnprocessableEntity,
                _ => StatusCodes.Status500InternalServerError
            };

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
    }
}
