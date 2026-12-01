
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerApi.Models.BuildingFloorStaircase;
using TowerApi.Services;
using TowerApi.Services.ApiResponses;
using TowerApi.Services.BuildingFloorStaircase;
using TowerApi.Services.Helper;

namespace TowerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BuildingFloorStaircasesController : ControllerBase
    {
        private readonly IBuildingFloorStaircaseService _service;
        private readonly ICurrentUser _currentUser;
        private readonly IApiResponseFactory _responseFactory;

        public BuildingFloorStaircasesController(
            IBuildingFloorStaircaseService service,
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
                var response = _responseFactory.Success(
                    resultCode,
                    messageKey,
                    data);

                return StatusCode(statusCode, response);
            }

            var error = _responseFactory.Error(resultCode, messageKey);

            return StatusCode(statusCode, error);
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] BuildingFloorStaircaseQueryRequest request)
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
            [FromBody] BuildingFloorStaircaseInsertRequest request)
        {
            var result = await _service.InsertAsync(
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] BuildingFloorStaircaseUpdateRequest request)
        {
            var result = await _service.UpdateAsync(
                id,
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> BulkSave(
            [FromBody] BuildingFloorStaircaseBulkSaveRequest request)
        {
            var result = await _service.BulkSaveAsync(
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        [HttpPatch("{id:long}/active")]
        public async Task<IActionResult> SetActive(
            long id,
            [FromBody] BuildingFloorStaircaseActiveRequest request)
        {
            var result = await _service.SetActiveAsync(
                id,
                request.IsActive);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _service.DeleteAsync(id);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }
    }
}
