using System.Collections.Generic;

namespace CRM_Api.DTOs
{
    public class UserListDto
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public bool IsActive { get; set; }
        public bool IsEmailConfirmed { get; set; }
    }

    public class UserCreateDto
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string> { "Staff" };
    }

    public class UserUpdateDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public bool IsActive { get; set; }
    }

    public class RoleDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class BulkStatusUpdateDto
    {
        public List<int> UserIds { get; set; } = new();
        public bool IsActive { get; set; }
    }

    public class BulkRoleUpdateDto
    {
        public List<int> UserIds { get; set; } = new();
        public List<string> Roles { get; set; } = new();
    }

    public class BulkIdListDto
    {
        public List<int> UserIds { get; set; } = new();
    }
}
