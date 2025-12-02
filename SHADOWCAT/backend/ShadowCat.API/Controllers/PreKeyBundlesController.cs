using Microsoft.AspNetCore.Mvc;
using ShadowCat.Core.Interfaces.Services;
using UserManagement.Core.DTOs.Response;
using System;
using System.Threading.Tasks;

namespace ShadowCat.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PreKeyBundlesController : ControllerBase
    {
        private readonly IPreKeyBundleService _preKeyBundleService;

        public PreKeyBundlesController(IPreKeyBundleService preKeyBundleService)
        {
            _preKeyBundleService = preKeyBundleService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetActiveBundle(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid user ID"));
            }

            var bundle = await _preKeyBundleService.GetActiveBundleAsync(userId);

            if (bundle == null)
            {
                return NotFound(ApiResponse<object>.NotFoundResponse("No active bundle found for user"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(bundle));
        }

        [HttpPut("{bundleId}/deactivate")]
        public async Task<IActionResult> DeactivateBundle(Guid bundleId)
        {
            if (bundleId == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid bundle ID"));
            }

            var result = await _preKeyBundleService.DeactivateBundleAsync(bundleId);

            if (result)
            {
                return Ok(ApiResponse<object>.SuccessResponse(null, "Bundle deactivated successfully"));
            }

            return NotFound(ApiResponse<object>.NotFoundResponse("Bundle not found"));
        }
    }
}