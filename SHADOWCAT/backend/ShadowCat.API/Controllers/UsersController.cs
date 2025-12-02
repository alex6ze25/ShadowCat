using Microsoft.AspNetCore.Mvc;
using ShadowCat.Core.DTOs.Requests;
using ShadowCat.Core.DTOs.Responses;
using ShadowCat.Core.Interfaces.Services;
using UserManagement.Core.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShadowCat.API.Controllers
{
    /// <summary>
    /// Controller pour gérer les utilisateurs et leur cryptographie
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        /// <summary>
        /// Récupère un utilisateur par son ID
        /// GET: api/users/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid user ID"));
            }

            var result = await _userService.GetByIdAsync(id);
            return result.Success ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Vérifie si un nom d'utilisateur est disponible
        /// GET: api/users/check-username/{username}
        /// </summary>
        [HttpGet("check-username/{username}")]
        public async Task<IActionResult> CheckUsernameAvailability(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Username is required"));
            }

            var isAvailable = !await _userService.UsernameExistsAsync(username);
            return Ok(ApiResponse<object>.SuccessResponse(new { username, available = isAvailable }));
        }

        /// <summary>
        /// Vérifie si un email est disponible
        /// GET: api/users/check-email/{email}
        /// </summary>
        [HttpGet("check-email/{email}")]

        /// <summary>
        /// Vérifie si un numéro de téléphone est disponible
        /// GET: api/users/check-phone/{phoneNumber}
        /// </summary>
        [HttpGet("check-phone/{phoneNumber}")]
        public async Task<IActionResult> CheckPhoneNumberAvailability(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Phone number is required"));
            }

            var isAvailable = !await _userService.PhoneNumberExistsAsync(phoneNumber);
            return Ok(ApiResponse<object>.SuccessResponse(new { phoneNumber, available = isAvailable }));
        }

        /// <summary>
        /// Met à jour la date de dernière connexion
        /// PUT: api/users/{id}/last-seen
        /// </summary>
        [HttpPut("{id}/last-seen")]
        public async Task<IActionResult> UpdateLastSeen(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid user ID"));
            }

            var result = await _userService.UpdateLastSeenAsync(id);
            return result.Success ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Définit le statut en ligne/hors ligne d'un utilisateur
        /// PUT: api/users/{id}/online-status
        /// </summary>
        [HttpPut("{id}/online-status")]
        public async Task<IActionResult> SetOnlineStatus(Guid id, [FromBody] bool isOnline)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid user ID"));
            }

            var result = await _userService.SetOnlineStatusAsync(id, isOnline);
            return result.Success ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Récupère le bundle cryptographique d'un utilisateur
        /// GET: api/users/{id}/bundle
        /// </summary>
        [HttpGet("{id}/bundle")]
        public async Task<IActionResult> GetUserBundle(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid user ID"));
            }

            var result = await _userService.GetUserBundleAsync(id);
            return result.Success ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Crée un nouveau bundle de clés pour un utilisateur (rotation)
        /// POST: api/users/{id}/bundle
        /// </summary>
        [HttpPost("{id}/bundle")]
        public async Task<IActionResult> CreateBundle(Guid id, [FromBody] CreateBundleRequest request)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Invalid user ID"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<object>.ValidationErrorResponse(GetValidationErrors()));
            }

            var result = await _userService.CreateBundleAsync(
                id,
                request.IdentityKeyPublic,
                request.SignedPreKeyPublic,
                request.SignedPreKeySignature,
                request.SignedPreKeyId,
                request.ExpiresAt);

            return result.Success ? Ok(result) : StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Méthode helper pour extraire les erreurs de validation du ModelState
        /// </summary>
        private Dictionary<string, List<string>> GetValidationErrors()
        {
            var errors = new Dictionary<string, List<string>>();

            foreach (var entry in ModelState)
            {
                if (entry.Value.Errors.Count > 0)
                {
                    errors[entry.Key] = new List<string>();
                    foreach (var error in entry.Value.Errors)
                    {
                        errors[entry.Key].Add(error.ErrorMessage);
                    }
                }
            }

            return errors;
        }
    }
}