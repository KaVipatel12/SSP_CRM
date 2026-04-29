using CRM_Api.Data;
using CRM_Api.DTOs;
using CRM_Api.Models.Entities.Operations;
using CRM_Api.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using CRM_Api.Services.Interfaces;

namespace CRM_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IUserContext _userContext;

        public JobsController(IJobService jobService, IUserContext userContext)
        {
            _jobService = jobService;
            _userContext = userContext;
        }

        private int? GetCurrentUserId()
        {
            return _userContext.UserId;
        }

        private bool IsAdmin()
        {
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            return roles.Contains("SuperAdmin") || roles.Contains("Admin");
        }

        [HttpGet]
        public async Task<ActionResult<JobPagedResponseDto>> GetJobs([FromQuery] JobFilterDto filter)
        {
            var result = await _jobService.GetJobsPagedAsync(filter);
            return Ok(result);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<List<Job>>> GetJobsByCustomerId(int customerId)
        {
            var result = await _jobService.GetJobsByCustomerIdAsync(customerId);
            return Ok(result);
        }

        [HttpGet("recurring-history/{id}")]
        public async Task<ActionResult<List<Job>>> GetRecurringHistory(int id)
        {
            var result = await _jobService.GetRecurringHistoryAsync(id);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JobDto>> GetJob(int id)
        {
            var job = await _jobService.GetJobByIdAsync(id);
            if (job == null) return NotFound();
            return Ok(job);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateJob([FromBody] JobCreateUpdateDto jobDto)
        {
            var jobId = await _jobService.CreateJobAsync(jobDto, GetCurrentUserId());
            return Ok(jobId);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJob(int id, [FromBody] JobCreateUpdateDto jobDto)
        {
            var success = await _jobService.UpdateJobAsync(id, jobDto, GetCurrentUserId());
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> ArchiveJob(int id)
        {
            var success = await _jobService.DeleteJobAsync(id, GetCurrentUserId(), IsAdmin());
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPost("{id}/tasks")]
        public async Task<ActionResult<JobTask>> AddTask(int id, [FromBody] string description)
        {
            var task = await _jobService.AddTaskAsync(id, description);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPut("tasks/{taskId}/toggle")]
        public async Task<IActionResult> ToggleTask(int taskId)
        {
            var success = await _jobService.ToggleTaskAsync(taskId);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("tasks/{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var success = await _jobService.DeleteTaskAsync(taskId);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPost("{id}/comments")]
        public async Task<ActionResult<JobComment>> AddComment(int id, [FromBody] string text)
        {
            var comment = await _jobService.AddCommentAsync(id, text, GetCurrentUserId());
            if (comment == null) return NotFound();
            return Ok(comment);
        }

        [HttpPut("comments/{commentId}")]
        public async Task<IActionResult> UpdateComment(int commentId, [FromBody] string text)
        {
            var success = await _jobService.UpdateCommentAsync(commentId, text, GetCurrentUserId());
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("comments/{commentId}")]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            var success = await _jobService.DeleteCommentAsync(commentId);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("stats")]
        public async Task<ActionResult<JobStatisticsDto>> GetStatistics([FromQuery] bool global = false)
        {
            var stats = await _jobService.GetStatisticsAsync(global, GetCurrentUserId());
            return Ok(stats);
        }

        [HttpPut("bulk/status")]
        public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkJobStatusUpdateDto payload)
        {
            await _jobService.BulkUpdateStatusAsync(payload.JobIds, payload.StatusId);
            return NoContent();
        }

        [HttpPut("bulk/temporary-assign")]
        public async Task<IActionResult> BulkTemporaryAssign([FromBody] BulkTemporaryAssignmentDto payload)
        {
            await _jobService.BulkTemporaryAssignAsync(payload, GetCurrentUserId());
            return NoContent();
        }

        [HttpPost("bulk/archive")]
        public async Task<IActionResult> BulkArchive([FromBody] List<int> jobIds)
        {
            var count = await _jobService.BulkArchiveJobsAsync(jobIds, GetCurrentUserId(), IsAdmin());
            return Ok(new { success = true, count });
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportJobs([FromQuery] JobFilterDto filter)
        {
            var bytes = await _jobService.ExportJobsToExcelAsync(filter);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"JobsExport_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        [HttpPut("{id}/close")]
        public async Task<IActionResult> CloseJob(int id)
        {
            var success = await _jobService.CloseJobAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
        [HttpPut("{id}/revert-temporary")]
        public async Task<IActionResult> RevertTemporaryAssignment(int id)
        {
            var success = await _jobService.RevertTemporaryAssignmentAsync(id, GetCurrentUserId());
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
