using CRM_Api.DTOs;
using CRM_Api.Models;
using CRM_Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;

namespace CRM_Api.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public AdminUserService(
            UserManager<User> userManager, 
            RoleManager<IdentityRole<int>> roleManager,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<IEnumerable<UserListDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<UserListDto>();

            foreach (var user in users)
            {
                var roles = (await _userManager.GetRolesAsync(user)).ToList();
                
                // If no roles are found, default to "Team Member" in the display list
                if (roles.Count == 0)
                {
                    roles.Add("Team Member");
                }
                else
                {
                    // Clean up "No Role" strings if they exist in the DB
                    for (int i = 0; i < roles.Count; i++)
                    {
                        if (roles[i].Equals("No Role", StringComparison.OrdinalIgnoreCase))
                        {
                            roles[i] = "Team Member";
                        }
                    }
                }

                userList.Add(new UserListDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = roles,
                    IsActive = !user.LockoutEnabled || user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.Now,
                    IsEmailConfirmed = user.EmailConfirmed
                });
            }

            return userList;
        }

        public async Task<UserListDto?> CreateUserAsync(UserCreateDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null) return null;

            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailConfirmed = false // Set to false to indicate "Invitation Pending"
            };

            // Create user with a random temporary password if none provided, or use provided
            var password = string.IsNullOrEmpty(dto.Password) ? Guid.NewGuid().ToString() + "1aA!" : dto.Password;
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded) return null;

            // Assign Roles
            if (dto.Roles != null && dto.Roles.Count > 0)
            {
                foreach (var role in dto.Roles)
                {
                    if (await _roleManager.RoleExistsAsync(role))
                    {
                        await _userManager.AddToRoleAsync(user, role);
                    }
                }
            }

            // Generate Welcome Email with Password Setup Link
            try 
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var encodedToken = System.Web.HttpUtility.UrlEncode(token);
                var setupLink = $"{_configuration["DashboardUrl"]?.Replace("/admin/jobs", "")}/reset-password?token={encodedToken}&email={user.Email}";

                var body = $@"
                    <div style='font-family: sans-serif; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px; max-width: 600px; margin: 0 auto; color: #1e293b;'>
                        <div style='text-align: center; margin-bottom: 24px;'>
                            <h1 style='color: #00897b; margin: 0;'>Welcome to SSP CRM!</h1>
                        </div>
                        <p style='font-size: 16px; line-height: 24px;'>Hello {user.FirstName},</p>
                        <p style='font-size: 16px; line-height: 24px;'>An account has been created for you on the <strong>SSP CRM</strong>. To get started, please click the button below to set your password and access your dashboard:</p>
                        
                        <div style='text-align: center; margin: 32px 0;'>
                            <a href='{setupLink}' style='display: inline-block; padding: 12px 24px; background-color: #00897b; color: #ffffff; text-decoration: none; border-radius: 6px; font-weight: 600; font-size: 16px;'>Set Up Your Account</a>
                        </div>
                        
                        <p style='font-size: 14px; color: #64748b;'>If the button doesn't work, copy and paste this link into your browser:</p>
                        <p style='font-size: 12px; color: #00897b; word-break: break-all;'>{setupLink}</p>
                        
                        <hr style='border: 0; border-top: 1px solid #e2e8f0; margin: 24px 0;' />
                        <p style='font-size: 14px; color: #64748b; margin-top: 0;'>This link will expire in 24 hours.</p>
                        <p style='font-size: 14px; color: #64748b;'>Best Regards,<br><strong>SSP Management Team</strong></p>
                    </div>";

                await _emailService.SendEmailAsync(user.Email!, "Welcome to SSP CRM - Account Created", body, "");
            }
            catch (Exception)
            {
                // Silently continue if email fails, but user is created
            }

            return new UserListDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = dto.Roles ?? new List<string>(),
                IsActive = true,
                IsEmailConfirmed = false
            };
        }

        public async Task<bool> ResendInvitationAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null || user.EmailConfirmed) return false;

            // Generate New Setup Link
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = System.Web.HttpUtility.UrlEncode(token);
            var setupLink = $"{_configuration["DashboardUrl"]?.Replace("/admin/jobs", "")}/reset-password?token={encodedToken}&email={user.Email}";

            var body = $@"
                <div style='font-family: sans-serif; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px; max-width: 600px; margin: 0 auto; color: #1e293b;'>
                    <div style='text-align: center; margin-bottom: 24px;'>
                        <h1 style='color: #00897b; margin: 0;'>Complete Your Account Setup</h1>
                    </div>
                    <p style='font-size: 16px; line-height: 24px;'>Hello {user.FirstName},</p>
                    <p style='font-size: 16px; line-height: 24px;'>This is a reminder to complete your account setup on the <strong>SSP CRM</strong>. Please click the button below to set your password and access your dashboard:</p>
                    
                    <div style='text-align: center; margin: 32px 0;'>
                        <a href='{setupLink}' style='display: inline-block; padding: 12px 24px; background-color: #00897b; color: #ffffff; text-decoration: none; border-radius: 6px; font-weight: 600; font-size: 16px;'>Set Up Your Account</a>
                    </div>
                    
                    <p style='font-size: 14px; color: #64748b;'>If the button doesn't work, copy and paste this link into your browser:</p>
                    <p style='font-size: 12px; color: #00897b; word-break: break-all;'>{setupLink}</p>
                    
                    <hr style='border: 0; border-top: 1px solid #e2e8f0; margin: 24px 0;' />
                    <p style='font-size: 14px; color: #64748b; margin-top: 0;'>This link will expire in 24 hours.</p>
                    <p style='font-size: 14px; color: #64748b;'>Best Regards,<br><strong>SSP Management Team</strong></p>
                </div>";

            await _emailService.SendEmailAsync(user.Email!, "Action Required: Complete Your SSP CRM Setup", body, "");
            return true;
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> UpdateUserAsync(UserUpdateDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.Id.ToString());
            if (user == null) return (false, new[] { "User not found" });

            var currentRoles = await _userManager.GetRolesAsync(user);

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            
            // Handle Active/Inactive status
            if (dto.IsActive)
            {
                user.LockoutEnd = null;
            }
            else
            {
                user.LockoutEnd = DateTimeOffset.MaxValue;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return (false, result.Errors.Select(e => e.Description));

            // Handle Roles change
            if (dto.Roles != null)
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                
                foreach (var role in dto.Roles)
                {
                    if (await _roleManager.RoleExistsAsync(role))
                    {
                        var roleResult = await _userManager.AddToRoleAsync(user, role);
                        if (!roleResult.Succeeded) return (false, roleResult.Errors.Select(e => e.Description));
                    }
                }
            }

            return (true, Array.Empty<string>());
        }

        public async Task<IEnumerable<RoleDto>> GetRolesAsync()
        {
            return await _roleManager.Roles
                .Select(r => new RoleDto { Name = r.Name ?? "" })
                .ToListAsync();
        }

        public async Task<bool> DeactivateUserAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return false;

            user.LockoutEnd = DateTimeOffset.MaxValue;
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<int> BulkUpdateStatusAsync(List<int> userIds, bool isActive)
        {
            var users = await _userManager.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();
            int count = 0;
            foreach (var user in users)
            {
                user.LockoutEnd = isActive ? null : DateTimeOffset.MaxValue;
                user.LockoutEnabled = true;
                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded) count++;
            }
            return count;
        }

        public async Task<int> BulkResendInvitationAsync(List<int> userIds)
        {
            var users = await _userManager.Users.Where(u => userIds.Contains(u.Id) && !u.EmailConfirmed).ToListAsync();
            int count = 0;
            foreach (var user in users)
            {
                var success = await ResendInvitationAsync(user.Id);
                if (success) count++;
            }
            return count;
        }

        public async Task<int> BulkUpdateRolesAsync(List<int> userIds, List<string> roles)
        {
            var users = await _userManager.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();
            int count = 0;
            foreach (var user in users)
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                
                foreach (var role in roles)
                {
                    if (await _roleManager.RoleExistsAsync(role))
                    {
                        await _userManager.AddToRoleAsync(user, role);
                    }
                }
                count++;
            }
            return count;
        }

        public async Task<byte[]> ExportUsersToExcelAsync(List<int>? userIds = null)
        {
            var query = _userManager.Users.AsQueryable();
            if (userIds != null && userIds.Any())
            {
                query = query.Where(u => userIds.Contains(u.Id));
            }

            var users = await query.ToListAsync();
            var userList = new List<UserListDto>();

            foreach (var user in users)
            {
                var roles = (await _userManager.GetRolesAsync(user)).ToList();
                userList.Add(new UserListDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = roles.Any() ? roles : new List<string> { "Team Member" },
                    IsActive = !user.LockoutEnabled || user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.Now,
                    IsEmailConfirmed = user.EmailConfirmed
                });
            }

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Staff List");
                
                // Header
                worksheet.Cells[1, 1].Value = "S.No";
                worksheet.Cells[1, 2].Value = "Name";
                worksheet.Cells[1, 3].Value = "Email";
                worksheet.Cells[1, 4].Value = "Roles";
                worksheet.Cells[1, 5].Value = "Status";
                worksheet.Cells[1, 6].Value = "Verified";

                using (var range = worksheet.Cells[1, 1, 1, 6])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(13, 148, 136)); // Teal color
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                // Data
                for (int i = 0; i < userList.Count; i++)
                {
                    var u = userList[i];
                    worksheet.Cells[i + 2, 1].Value = i + 1;
                    worksheet.Cells[i + 2, 2].Value = $"{u.FirstName} {u.LastName}";
                    worksheet.Cells[i + 2, 3].Value = u.Email;
                    worksheet.Cells[i + 2, 4].Value = string.Join(", ", u.Roles);
                    worksheet.Cells[i + 2, 5].Value = u.IsActive ? "Active" : "Inactive";
                    worksheet.Cells[i + 2, 6].Value = u.IsEmailConfirmed ? "Yes" : "Awaiting Onboard";
                }

                worksheet.Cells.AutoFitColumns();
                return await package.GetAsByteArrayAsync();
            }
        }
    }
}
