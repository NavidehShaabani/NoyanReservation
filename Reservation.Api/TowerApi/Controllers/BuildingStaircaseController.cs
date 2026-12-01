using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TowerApi.Models.BuildingStaircase;
using TowerApi.Services;
using TowerApi.Services.ApiResponses;
using TowerApi.Services.BuildingStaircase;
using TowerApi.Services.Helper;


namespace TowerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BuildingStaircasesController : ControllerBase
    {
        private readonly IBuildingStaircaseService _service;
        private readonly ICurrentUser _currentUser;
        private readonly IApiResponseFactory _responseFactory;

        public BuildingStaircasesController(
            IBuildingStaircaseService service,
            ICurrentUser currentUser,
            IApiResponseFactory responseFactory)
        {
            _service = service;
            _currentUser = currentUser;
            _responseFactory = responseFactory;
        }

        private IActionResult CreateResponse(
            int resultCode, string messageKey, object? data = null)
        {
            var statusCode = ApiResponseMessageMapper.GetHttpStatusCode(resultCode);

            if (statusCode >= 200 && statusCode < 300)
            {
                var response = _responseFactory.Success(
                    resultCode, messageKey, data);

                return StatusCode(statusCode, response);
            }

            var error = _responseFactory.Error(resultCode, messageKey);
            return StatusCode(statusCode, error);
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] BuildingStaircaseQueryRequest request)
        {
            var result = await _service.GetAsync(request);
            return CreateResponse(result.ResultCode, result.MessageKey, result.Data);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _service.GetByIdAsync(id);
            return CreateResponse(result.ResultCode, result.MessageKey, result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(
            [FromBody] BuildingStaircaseInsertRequest request)
        {
            var result = await _service.InsertAsync(
                request, _currentUser.UserId ?? 0);

            return CreateResponse(result.ResultCode, result.MessageKey);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] BuildingStaircaseUpdateRequest request)
        {
            var result = await _service.UpdateAsync(
                id, request, _currentUser.UserId ?? 0);

            return CreateResponse(result.ResultCode, result.MessageKey);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> BulkSave(
            [FromBody] BuildingStaircaseBulkSaveRequest request)
        {
            var result = await _service.BulkSaveAsync(
                request, _currentUser.UserId ?? 0);

            return CreateResponse(result.ResultCode, result.MessageKey);
        }

        [HttpPatch("{id:long}/active")]
        public async Task<IActionResult> SetActive(
            long id,
            [FromBody] BuildingStaircaseActiveRequest request)
        {
            var result = await _service.SetActiveAsync(
                id, request.IsActive, _currentUser.UserId ?? 0);

            return CreateResponse(result.ResultCode, result.MessageKey);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _service.DeleteAsync(
                id, _currentUser.UserId ?? 0);

            return CreateResponse(result.ResultCode, result.MessageKey);
        }
    }
}
