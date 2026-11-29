using Business.Abstracts;
using Business.Dtos.User.Requests;
using Core.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // Not: Kullanıcı oluşturma yalnızca api/Auths/register üzerinden yapılır.
        // Eski "Add" endpoint'i şifre hash'ini doğrudan istemciden alıyordu ve kaldırıldı.

        /// <summary>Kullanıcı yalnızca kendi bilgilerini güncelleyebilir (admin herkesi).</summary>
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateUserRequest updateUserRequest)
        {
            if (!IsSelfOrAdmin(updateUserRequest.Id))
                return Forbid();
            var result = await _userService.UpdateAsync(updateUserRequest);
            return Ok(result);
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteAsync([FromQuery] Guid userId)
        {
            if (!IsSelfOrAdmin(userId))
                return Forbid();
            var result = await _userService.DeleteAsync(userId);
            return Ok(result);
        }

        /// <summary>Tüm kullanıcıların listesi yalnızca admin içindir (UserManager'da SecuredOperation).</summary>
        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()
        {
            var result = await _userService.GetListAsync();
            return Ok(result);
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById([FromQuery] Guid userId)
        {
            if (!IsSelfOrAdmin(userId))
                return Forbid();
            var result = await _userService.GetByIdAsync(userId);
            return Ok(result);
        }

        // Eski "GetByMail" endpoint'i User entity'sini (PasswordHash ve PasswordSalt dahil)
        // döndürüyordu; kaldırıldı. Yerine şifre bilgisi içermeyen GetUserByMail kullanılır.

        [HttpGet("GetUserByMail")]
        public async Task<IActionResult> GetUserByMail([FromQuery] string email)
        {
            bool isSelf = string.Equals(User.GetEmail(), email, StringComparison.OrdinalIgnoreCase);
            if (!isSelf && !User.IsAdmin())
                return Forbid();
            var result = await _userService.GetUserByMailAsync(email);
            return Ok(result);
        }

        /// <summary>Mevcut şifre doğrulanarak şifre değiştirilir (UserId sahiplik filtresiyle kontrol edilir).</summary>
        [HttpPut("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest changePasswordRequest)
        {
            await _userService.ChangePasswordAsync(changePasswordRequest);
            return Ok();
        }

        private bool IsSelfOrAdmin(Guid userId) => User.GetUserId() == userId || User.IsAdmin();
    }
}
