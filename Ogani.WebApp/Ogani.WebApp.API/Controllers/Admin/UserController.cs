using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ogani.WebApp.Business.Exceptions;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DTOs.AppUserDTO;
using System.Security.Claims;

namespace Ogani.WebApp.API.Controllers
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AppUserController : ControllerBase
    {
        private readonly IUserService _service;

        public AppUserController(IUserService service)
        {
            _service = service;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] AppUserFilterDTO filter)
        {
            if (filter == null)
                filter = new AppUserFilterDTO();

            if (filter.Page <= 0)
                filter.Page = 1;

            if (filter.PageSize <= 0)
                filter.PageSize = 10;

            filter.ExcludeUserId = CurrentUserId;

            return Ok(await _service.GetPagedAsync(filter));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpPut("{id}/roles")]
        public async Task<IActionResult> UpdateRoles(string id, [FromBody] UpdateUserRolesDTO dto)
        {
            try
            {
                await _service.UpdateRolesAsync(dto, CurrentUserId);
                return NoContent();
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(ex.Errors);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/lock")]
        public async Task<IActionResult> Lock(string id, [FromBody] DateTimeOffset? until)
        {
            try
            {
                await _service.LockAsync(id, until, CurrentUserId);
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/unlock")]
        public async Task<IActionResult> Unlock(string id)
        {
            try
            {
                await _service.UnlockAsync(id);
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _service.DeleteAsync(id, CurrentUserId);
                return NoContent();
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}