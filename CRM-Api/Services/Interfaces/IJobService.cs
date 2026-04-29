using CRM_Api.DTOs;
using CRM_Api.Models.Entities.Operations;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_Api.Services.Interfaces
{
    public interface IJobService
    {
        Task<JobPagedResponseDto> GetJobsPagedAsync(JobFilterDto filter);
        Task<List<Job>> GetJobsByCustomerIdAsync(int customerId);
        Task<List<Job>> GetRecurringHistoryAsync(int id);
        Task<JobDto?> GetJobByIdAsync(int id);
        Task<int> CreateJobAsync(JobCreateUpdateDto jobDto, int? currentUserId);
        Task<bool> UpdateJobAsync(int id, JobCreateUpdateDto jobDto, int? currentUserId);
        Task<bool> DeleteJobAsync(int id, int? currentUserId, bool isAdmin);
        Task<JobTask?> AddTaskAsync(int jobId, string description);
        Task<bool> ToggleTaskAsync(int taskId);
        Task<bool> DeleteTaskAsync(int taskId);
        Task<JobComment?> AddCommentAsync(int jobId, string text, int? currentUserId);
        Task<bool> UpdateCommentAsync(int commentId, string text, int? currentUserId);
        Task<bool> DeleteCommentAsync(int commentId);
        Task<JobStatisticsDto> GetStatisticsAsync(bool global, int? currentUserId);
        Task<bool> BulkUpdateStatusAsync(List<int> jobIds, int statusId);
        Task<bool> BulkTemporaryAssignAsync(BulkTemporaryAssignmentDto payload, int? currentUserId);
        Task<int> BulkArchiveJobsAsync(List<int> jobIds, int? currentUserId, bool isAdmin);
        Task<byte[]> ExportJobsToExcelAsync(JobFilterDto filter);
        Task<bool> CloseJobAsync(int id);
        Task<bool> RevertTemporaryAssignmentAsync(int jobId, int? currentUserId);
    }
}
