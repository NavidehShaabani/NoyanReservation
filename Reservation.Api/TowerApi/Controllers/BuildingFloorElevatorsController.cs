using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerApi.Models.BuildingFloorElevator;
using TowerApi.Services;
using TowerApi.Services.ApiResponses;
using TowerApi.Services.BuildingFloorElevator;
using TowerApi.Services.Helper;

namespace TowerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BuildingFloorElevatorsController : ControllerBase
    {
        private readonly IBuildingFloorElevatorService _service;
        private readonly ICurrentUser _currentUser;
        private readonly IApiResponseFactory _responseFactory;

        public BuildingFloorElevatorsController(
            IBuildingFloorElevatorService service,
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
                    _responseFactory.Success(
                        resultCode,
                        messageKey,
                        data));
            }

            return StatusCode(
                statusCode,
                _responseFactory.Error(resultCode, messageKey));
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] BuildingFloorElevatorGetRequest request)
        {
            var result = await _service.GetAsync(request);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            [FromQuery] long buildingId)
        {
            var result = await _service.GetByIdAsync(id, buildingId);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(
            [FromBody] BuildingFloorElevatorInsertRequest request)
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
            [FromBody] BuildingFloorElevatorUpdateRequest request)
        {
            var result = await _service.UpdateAsync(id, request);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> BulkSave(
            [FromBody] BuildingFloorElevatorBulkSaveRequest request)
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
            [FromBody] BuildingFloorElevatorSetActiveRequest request)
        {
            var result = await _service.SetActiveAsync(id, request);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            [FromQuery] long buildingId)
        {
            var result = await _service.DeleteAsync(id, buildingId);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }
    }
}
