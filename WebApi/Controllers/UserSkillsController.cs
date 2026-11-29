using Business.Abstracts;
using Business.Dtos.UserSkill.Requests;
using Core.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    /// <summary>
    /// Kullanıcının yetkinlikleri (UserSkill). Servis vardı ancak dışarıya açılmamıştı;
    /// profil sayfasındaki "Yetkinliklerim" bölümü bu endpoint'leri kullanır.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UserSkillsController : ControllerBase
    {
        private readonly IUserSkillService _userSkillService;

        public UserSkillsController(IUserSkillService userSkillService)
        {
            _userSkillService = userSkillService;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CreateUserSkillRequest createUserSkillRequest)
        {
            var result = await _userSkillService.AddAsync(createUserSkillRequest);
            return Ok(result);
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteUserSkillRequest deleteUserSkillRequest)
        {
            var result = await _userSkillService.DeleteAsync(deleteUserSkillRequest);
            return Ok(result);
        }

        [HttpGet("GetListByUserId")]
        public async Task<IActionResult> GetListByUserId([FromQuery] Guid userId)
        {
            var result = await _userSkillService.GetListByUserIdAsync(userId);
            return Ok(result);
        }

        [HttpGet("GetList")]
        public async Task<IActionResult> GetList()
        {
            if (!User.IsAdmin())
                return Forbid();
            var result = await _userSkillService.GetListAsync();
            return Ok(result);
        }
    }
}
