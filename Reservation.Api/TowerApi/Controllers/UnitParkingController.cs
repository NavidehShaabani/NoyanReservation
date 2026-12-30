using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerApi.Models.UnitParking;
using TowerApi.Services;
using TowerApi.Services.ApiResponses;
using TowerApi.Services.Helper;
using TowerApi.Services.UnitParking;

namespace TowerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UnitParkingController : ControllerBase
    {
        private readonly IUnitParkingService _service;
        private readonly ICurrentUser _currentUser;
        private readonly IApiResponseFactory _responseFactory;

        public UnitParkingController(
            IUnitParkingService service,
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

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] UnitParkingGetRequest request)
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

        [HttpGet("by-unit/{unitId:long}")]
        public async Task<IActionResult> GetByUnitId(
            long unitId,
            [FromQuery] UnitParkingGetByUnitIdRequest request)
        {
            var result = await _service.GetByUnitIdAsync(unitId, request);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(
            [FromBody] UnitParkingInsertRequest request)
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
            [FromBody] UnitParkingUpdateRequest request)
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
            [FromBody] UnitParkingBulkSaveRequest request)
        {
            var result = await _service.BulkSaveAsync(
                request,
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
    }
}