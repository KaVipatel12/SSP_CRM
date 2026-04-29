using CRM_Api.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_Api.Services.Interfaces
{
    public interface IAdminUserService
    {
        Task<IEnumerable<UserListDto>> GetAllUsersAsync();
        Task<UserListDto?> CreateUserAsync(UserCreateDto dto);
        Task<(bool Succeeded, IEnumerable<string> Errors)> UpdateUserAsync(UserUpdateDto dto);
        Task<IEnumerable<RoleDto>> GetRolesAsync();
        Task<bool> DeactivateUserAsync(int id);
        Task<bool> ResendInvitationAsync(int userId);
        Task<int> BulkUpdateStatusAsync(List<int> userIds, bool isActive);
        Task<int> BulkResendInvitationAsync(List<int> userIds);
        Task<int> BulkUpdateRolesAsync(List<int> userIds, List<string> roles);
        Task<byte[]> ExportUsersToExcelAsync(List<int>? userIds = null);
    }
}
