using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRM_Api.Models;
using CRM_Api.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CRM_Api.Services.Interfaces;

namespace CRM_Api.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAdminUserService _adminUserService;
        private readonly UserManager<User> _userManager;

        public AdminUsersController(IAdminUserService adminUserService, UserManager<User> userManager)
        {
            _adminUserService = adminUserService;
            _userManager = userManager;
        }

        // GET: api/AdminUsers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserListDto>>> GetUsers()
        {
            var users = await _adminUserService.GetAllUsersAsync();
            return Ok(users);
        }

        // POST: api/AdminUsers
        [HttpPost]
        public async Task<ActionResult<UserListDto>> CreateUser(UserCreateDto dto)
        {
            var user = await _adminUserService.CreateUserAsync(dto);
            if (user == null)
            {
                return BadRequest(new { Message = "Failed to create user. Email might already exist or password requirements not met." });
            }

            return Ok(user);
        }

        // PUT: api/AdminUsers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserUpdateDto dto)
        {
            dto.Id = id; // Force sync ID from URL to DTO
            
            var updateResult = await _adminUserService.UpdateUserAsync(dto);
            if (!updateResult.Succeeded) 
            {
                return BadRequest(new { Message = string.Join(", ", updateResult.Errors) });
            }

            return NoContent();
        }

        // GET: api/AdminUsers/roles
        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetRoles()
        {
            var roles = await _adminUserService.GetRolesAsync();
            return Ok(roles);
        }

        // DELETE: api/AdminUsers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            // Security Check
            var currentUser = await _userManager.GetUserAsync(User);
            var isSuperAdmin = await _userManager.IsInRoleAsync(currentUser, "SuperAdmin");
            
            var targetUser = await _userManager.FindByIdAsync(id.ToString());
            if (targetUser == null) return NotFound();
            
            var isTargetAdmin = await _userManager.IsInRoleAsync(targetUser, "Admin") || await _userManager.IsInRoleAsync(targetUser, "SuperAdmin");

            if (!isSuperAdmin && isTargetAdmin)
            {
                return BadRequest(new { Message = "Only Super Admins can deactivate other administrators." });
            }

            var success = await _adminUserService.DeactivateUserAsync(id);
            if (!success) return NotFound();

            return NoContent();
        }
        [HttpPost("resend-invitation/{id}")]
        public async Task<IActionResult> ResendInvitation(int id)
        {
            var result = await _adminUserService.ResendInvitationAsync(id);
            if (!result) return BadRequest(new { message = "Failed to resend invitation. User may already be confirmed or not found." });
            return Ok(new { message = "Invitation resent successfully." });
        }

        // POST: api/AdminUsers/bulk-status
        [HttpPost("bulk-status")]
        public async Task<IActionResult> BulkUpdateStatus(BulkStatusUpdateDto dto)
        {
            var count = await _adminUserService.BulkUpdateStatusAsync(dto.UserIds, dto.IsActive);
            return Ok(new { Message = $"{count} users updated successfully." });
        }

        // POST: api/AdminUsers/bulk-resend
        [HttpPost("bulk-resend")]
        public async Task<IActionResult> BulkResendInvitation(BulkIdListDto dto)
        {
            var count = await _adminUserService.BulkResendInvitationAsync(dto.UserIds);
            return Ok(new { Message = $"Invitations resent to {count} users." });
        }

        // POST: api/AdminUsers/bulk-roles
        [HttpPost("bulk-roles")]
        public async Task<IActionResult> BulkUpdateRoles(BulkRoleUpdateDto dto)
        {
            var count = await _adminUserService.BulkUpdateRolesAsync(dto.UserIds, dto.Roles);
            return Ok(new { Message = $"Roles updated for {count} users." });
        }

        // GET: api/AdminUsers/export
        [HttpGet("export")]
        public async Task<IActionResult> ExportAllUsers()
        {
            var fileBytes = await _adminUserService.ExportUsersToExcelAsync();
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "StaffList.xlsx");
        }

        // POST: api/AdminUsers/export-selected
        [HttpPost("export-selected")]
        public async Task<IActionResult> ExportSelectedUsers(BulkIdListDto dto)
        {
            var fileBytes = await _adminUserService.ExportUsersToExcelAsync(dto.UserIds);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SelectedStaff.xlsx");
        }
    }
}
