using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerApi.Models.BuildingParkings;
using TowerApi.Services;
using TowerApi.Services.ApiResponses;
using TowerApi.Services.BuildingParkings;
using TowerApi.Services.Helper;

namespace TowerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BuildingParkingsController : ControllerBase
    {
        private readonly IBuildingParkingService _service;
        private readonly ICurrentUser _currentUser;
        private readonly IApiResponseFactory _responseFactory;

        public BuildingParkingsController(
            IBuildingParkingService service,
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
            [FromQuery] BuildingParkingGetRequest request)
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
            [FromBody] BuildingParkingInsertRequest request)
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
            [FromBody] BuildingParkingUpdateRequest request)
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
            [FromBody] BuildingParkingBulkSaveRequest request)
        {
            var result = await _service.BulkSaveAsync(
                request,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }

        [HttpDelete("{buildingid:long}")]
        public async Task<IActionResult> Delete(long buildingid)
        {
            var result = await _service.DeleteAsync(
                buildingid,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }
        // DELETE: api/BuildingParkings/by-floor/10
        [HttpDelete("by-floor/{buildingFloorId:long}")]
        public async Task<IActionResult> DeleteByFloor(long buildingFloorId)
        {
            var result = await _service.DeleteByFloorAsync(
                buildingFloorId,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey,
                result.Data);
        }

        // DELETE: api/BuildingParkings/by-id/15
        [HttpDelete("by-id/{buildingParkingId:long}")]
        public async Task<IActionResult> DeleteById(long buildingParkingId)
        {
            var result = await _service.DeleteByIdAsync(
                buildingParkingId,
                _currentUser.UserId ?? 0);

            return CreateResponse(
                result.ResultCode,
                result.MessageKey);
        }
    }
}