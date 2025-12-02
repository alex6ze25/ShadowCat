using Microsoft.AspNetCore.Mvc;
using ShadowCat.Core.Interfaces.Services;
using UserManagement.Core.DTOs.Response;
using System;
using System.Threading.Tasks;

namespace ShadowCat.API.Controllers
{
    /// <summary>
    /// Controller pour gérer les OneTimePreKeys
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OneTimePreKeysController : ControllerBase
    {
        private readonly IOneTimePreKeyService _oneTimePreKeyService;

        public OneTimePreKeysController(IOneTimePreKeyService oneTimePreKeyService)
        {
            _oneTimePreKeyService = oneTimePreKeyService;
        }

        /// <summary>
        /// Récupère et consomme une clé one-time disponible
        /// POST: api/onetimeprekeys/{bundleId}/consume
        /// </summary>
        [HttpPost("{bundleId}/consume")]
        public async Task<IActionResult> ConsumeOneTimeKey(Guid bundleId)
        {
            if (bundleId == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid bundle ID"));
            }

            var key = await _oneTimePreKeyService.ConsumeOneTimeKeyAsync(bundleId);

            if (key == null)
            {
                return NotFound(ApiResponse<object>.NotFoundResponse("No available one-time keys found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(key, "One-time key consumed successfully"));
        }

        /// <summary>
        /// Récupère toutes les clés one-time d'un bundle
        /// GET: api/onetimeprekeys/bundle/{bundleId}
        /// </summary>
        [HttpGet("bundle/{bundleId}")]
        public async Task<IActionResult> GetBundleKeys(Guid bundleId)
        {
            if (bundleId == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid bundle ID"));
            }

            var keys = await _oneTimePreKeyService.GetKeysAsync(bundleId);

            return Ok(ApiResponse<object>.SuccessResponse(keys, $"Retrieved {keys.Count()} one-time keys"));
        }
    }
}