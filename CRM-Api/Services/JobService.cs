using CRM_Api.Data;
using CRM_Api.DTOs;
using CRM_Api.Models.Entities.Operations;
using CRM_Api.Services.Interfaces;
using CRM_Api.Helpers;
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
    public class JobService : IJobService
    {
        private readonly AppDbContext _context;
        private readonly IUserContext _userContext;
        private readonly IJobNotificationService _notificationService;

        public JobService(AppDbContext context, IUserContext userContext, IJobNotificationService notificationService)
        {
            _context = context;
            _userContext = userContext;
            _notificationService = notificationService;
        }

        public async Task<JobPagedResponseDto> GetJobsPagedAsync(JobFilterDto filter)
        {
            var query = _context.Jobs
                .Include(j => j.Customer)
                    .ThenInclude(c => c.ContactInfo)
                .Include(j => j.JobType)
                .Include(j => j.Status)
                .AsQueryable();

            // Filtering
            if (!string.IsNullOrWhiteSpace(filter.SearchString))
            {
                var search = filter.SearchString.ToLower();
                query = query.Where(j => j.Caption.ToLower().Contains(search) || 
                                         (j.Description != null && j.Description.ToLower().Contains(search)) ||
                                         (j.CustomerId.HasValue && j.Customer.Name.ToLower().Contains(search)));
            }

            if (filter.StatusId.HasValue) 
            {
                query = query.Where(j => j.CurrentStage == filter.StatusId);
            }
            else 
            {
                query = query.Where(j => j.CurrentStage != 10 && j.CurrentStage != 12);
            }

            if (filter.Priority.HasValue) 
            {
                if (filter.Priority == 3) // Overdue
                {
                    query = query.Where(j => j.Deadline.HasValue && j.Deadline.Value < DateTime.Now);
                }
                else
                {
                    query = query.Where(j => j.Priority == filter.Priority);
                }
            }

            if (filter.JobTypeId.HasValue) query = query.Where(j => j.JobTypeId == filter.JobTypeId);
            if (filter.OwnerId.HasValue) query = query.Where(j => j.OwnerId == filter.OwnerId);
            if (filter.ResponsibleId.HasValue) query = query.Where(j => j.ResponsibleId == filter.ResponsibleId);
            if (filter.CreatedUserId.HasValue) query = query.Where(j => j.CreatedUserId == filter.CreatedUserId);
            if (filter.CustomerId.HasValue) query = query.Where(j => j.CustomerId == filter.CustomerId);
            
            if (filter.IsActive.HasValue) 
            {
                query = query.Where(j => j.IsActive == filter.IsActive.Value);
            }
            else if (filter.StatusId == 12 || filter.StatusId == 10)
            {
                query = query.Where(j => j.IsActive || !j.IsActive); 
            }
            else
            {
                query = query.Where(j => j.IsActive);
            }

            if (filter.IsRecurring.HasValue) query = query.Where(j => j.IsRecurring == filter.IsRecurring);
            if (filter.IsInternal.HasValue) query = query.Where(j => j.IsInternal == filter.IsInternal);
            if (filter.DeadlineFrom.HasValue) query = query.Where(j => j.Deadline >= filter.DeadlineFrom);
            if (filter.DeadlineTo.HasValue) query = query.Where(j => j.Deadline <= filter.DeadlineTo);

            var totalCount = await query.CountAsync();

            // Sorting
            if (!string.IsNullOrEmpty(filter.OrderBy))
            {
                bool isDescending = filter.OrderDirection?.ToLower() == "desc";
                switch (filter.OrderBy.ToLower())
                {
                    case "caption": query = isDescending ? query.OrderByDescending(j => j.Caption) : query.OrderBy(j => j.Caption); break;
                    case "deadline":
                    case "daysleft": query = isDescending ? query.OrderByDescending(j => j.Deadline) : query.OrderBy(j => j.Deadline); break;
                    case "priority": query = isDescending ? query.OrderByDescending(j => j.Priority) : query.OrderBy(j => j.Priority); break;
                    case "status": query = isDescending ? query.OrderByDescending(j => j.Status != null ? j.Status.StatusName : "") : query.OrderBy(j => j.Status != null ? j.Status.StatusName : ""); break;
                    case "customer": query = isDescending ? query.OrderByDescending(j => j.Customer != null ? j.Customer.Name : "") : query.OrderBy(j => j.Customer != null ? j.Customer.Name : ""); break;
                    default: query = query.OrderByDescending(j => j.CreatedDateTime); break;
                }
            }
            else
            {
                query = query.OrderByDescending(j => j.CreatedDateTime);
            }

            var jobs = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            // Populate User Names
            var userIds = jobs.Where(j => j.CreatedUserId.HasValue).Select(j => j.CreatedUserId.Value).Distinct().ToList();
            var users = await _context.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();

            var jobDtos = jobs.Select(j => {
                var creator = users.FirstOrDefault(u => u.Id == j.CreatedUserId);
                return new JobDto
                {
                    Id = j.Id,
                    CustomerId = j.CustomerId,
                    CustomerName = j.Customer?.Name ?? (j.IsInternal ? "INTERNAL" : "UNASSIGNED"),
                    CustomerCode = j.Customer?.Code,
                    IsInternal = j.IsInternal,
                    JobTypeId = j.JobTypeId,
                    JobTypeName = j.JobType?.Type ?? "Unknown",
                    Caption = j.Caption,
                    Description = j.Description,
                    Priority = j.Priority,
                    CurrentStage = j.CurrentStage,
                    StatusName = j.Status?.StatusName ?? "New",
                    StatusColor = j.Status?.Color,
                    StatusIcon = j.Status?.Icon,
                    AssignDate = j.CreatedDateTime,
                    StartDate = j.StartDate,
                    Deadline = j.Deadline,
                    DaysLeft = j.Deadline.HasValue ? (int?)(j.Deadline.Value - DateTime.Now).TotalDays : null,
                    OwnerId = j.OwnerId,
                    ResponsibleId = j.ResponsibleId,
                    OriginalResponsibleId = j.OriginalResponsibleId,
                    TemporaryAssignmentUntil = j.TemporaryAssignmentUntil,
                    TemporaryAssignmentNote = j.TemporaryAssignmentNote,
                    Period = j.Period,
                    RecurringMode = j.RecurringMode,
                    TargetEndDate = j.TargetEndDate,
                    DueDateDays = j.DueDateDays,
                    DueDateBasis = j.DueDateBasis,
                    IsActive = j.IsActive,
                    IsRecurring = j.IsRecurring,
                    CreatedUserId = j.CreatedUserId,
                    CreatedUserName = creator != null ? $"{creator.FirstName} {creator.LastName}" : "System",
                    CreatedDateTime = j.CreatedDateTime
                };
            }).ToList();

            return new JobPagedResponseDto
            {
                Items = jobDtos,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public async Task<List<Job>> GetJobsByCustomerIdAsync(int customerId)
        {
            return await _context.Jobs
                .Include(j => j.Status)
                .Include(j => j.JobType)
                .Where(j => j.CustomerId == customerId && j.IsActive)
                .OrderByDescending(j => j.CreatedDateTime)
                .ToListAsync();
        }

        public async Task<List<Job>> GetRecurringHistoryAsync(int id)
        {
            var currentJob = await _context.Jobs.FindAsync(id);
            if (currentJob == null) return new List<Job>();

            // 1. Find the Root Job of this entire recurring lineage
            // We traverse UP until we find a job with no parent.
            var rootJob = currentJob;
            var visitedIds = new HashSet<int> { rootJob.Id }; // Prevent infinite loops in case of data corruption
            
            while (rootJob.ParentJobId.HasValue)
            {
                var parent = await _context.Jobs.FindAsync(rootJob.ParentJobId.Value);
                if (parent == null || visitedIds.Contains(parent.Id)) break;
                
                rootJob = parent;
                visitedIds.Add(rootJob.Id);
            }

            // 2. Find the entire lineage (all jobs connected in this chain)
            // Strategy: Since finding all descendants in a single non-recursive query can be complex,
            // and recurring chains are usually short (<100), we'll find the Root and then all children.
            // A more efficient way for EF: find all jobs that share the same lineage by following the links.
            
            var fullLineage = new List<Job> { rootJob };
            var currentParentId = rootJob.Id;

            while (true)
            {
                var child = await _context.Jobs
                    .Include(j => j.Status)
                    .Include(j => j.JobType)
                    .FirstOrDefaultAsync(j => j.ParentJobId == currentParentId);
                
                if (child == null || fullLineage.Any(x => x.Id == child.Id)) break;

                fullLineage.Add(child);
                currentParentId = child.Id;
            }

            // Also ensure the root has its includes if it wasn't fetched in the loop
            if (fullLineage.Count > 0 && (fullLineage[0].Status == null || fullLineage[0].JobType == null))
            {
                var rootWithIncludes = await _context.Jobs
                    .Include(j => j.Status)
                    .Include(j => j.JobType)
                    .FirstOrDefaultAsync(j => j.Id == fullLineage[0].Id);
                
                if (rootWithIncludes != null) fullLineage[0] = rootWithIncludes;
            }

            return fullLineage.OrderByDescending(j => j.Period).ToList();
        }

        public async Task<JobDto?> GetJobByIdAsync(int id)
        {
            var j = await _context.Jobs
                .Include(j => j.Customer).ThenInclude(c => c.ContactInfo)
                .Include(j => j.JobType)
                .Include(j => j.Status)
                .Include(j => j.Tasks)
                .Include(j => j.Comments)
                .Include(j => j.History)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (j == null) return null;

            // Fetch all involved users to populate names
            var allUserIds = new HashSet<int>();
            if (j.CreatedUserId.HasValue) allUserIds.Add(j.CreatedUserId.Value);
            foreach (var c in j.Comments) allUserIds.Add(c.UserId);
            foreach (var h in j.History) allUserIds.Add(h.UserId);
            
            var users = await _context.Users.Where(u => allUserIds.Contains(u.Id)).ToListAsync();
            var creator = users.FirstOrDefault(u => u.Id == j.CreatedUserId);

            return new JobDto
            {
                Id = j.Id,
                CustomerId = j.CustomerId,
                CustomerName = j.Customer?.Name ?? (j.IsInternal ? "INTERNAL" : "UNASSIGNED"),
                CustomerCode = j.Customer?.Code,
                CustomerEmail = j.Customer?.ContactInfo?.Email,
                CustomerPhone = j.Customer?.ContactInfo?.CellPhone,
                IsInternal = j.IsInternal,
                JobTypeId = j.JobTypeId,
                JobTypeName = j.JobType?.Type ?? "Unknown",
                Caption = j.Caption,
                Description = j.Description,
                Priority = j.Priority,
                CurrentStage = j.CurrentStage,
                StatusName = j.Status?.StatusName ?? "New",
                StatusColor = j.Status?.Color,
                StatusIcon = j.Status?.Icon,
                AssignDate = j.CreatedDateTime,
                StartDate = j.StartDate,
                Deadline = j.Deadline,
                DaysLeft = j.Deadline.HasValue ? (int?)(j.Deadline.Value - DateTime.Now).TotalDays : null,
                OwnerId = j.OwnerId,
                ResponsibleId = j.ResponsibleId,
                OriginalResponsibleId = j.OriginalResponsibleId,
                TemporaryAssignmentUntil = j.TemporaryAssignmentUntil,
                TemporaryAssignmentNote = j.TemporaryAssignmentNote,
                Period = j.Period,
                RecurringMode = j.RecurringMode,
                TargetEndDate = j.TargetEndDate,
                DueDateDays = j.DueDateDays,
                DueDateBasis = j.DueDateBasis,
                IsActive = j.IsActive,
                IsRecurring = j.IsRecurring,
                CreatedUserId = j.CreatedUserId,
                CreatedUserName = creator != null ? $"{creator.FirstName} {creator.LastName}" : "System",
                CreatedDateTime = j.CreatedDateTime,
                Tasks = j.Tasks.OrderBy(t => t.Sequence).Select(t => new JobTaskDto
                {
                    Id = t.Id,
                    JobId = t.JobId,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    CompletedDate = t.CompletedDate,
                    Sequence = t.Sequence
                }).ToList(),
                Comments = j.Comments.OrderByDescending(c => c.CreatedDateTime).Select(c => {
                    var user = users.FirstOrDefault(u => u.Id == c.UserId);
                    return new JobCommentDto
                    {
                        Id = c.Id,
                        JobId = c.JobId,
                        UserId = c.UserId,
                        UserName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown",
                        Text = c.Text,
                        CreatedDateTime = c.CreatedDateTime
                    };
                }).ToList(),
                History = j.History.OrderByDescending(h => h.Timestamp).Select(h => {
                    var user = users.FirstOrDefault(u => u.Id == h.UserId);
                    return new JobHistoryDto
                    {
                        Id = h.Id,
                        JobId = h.JobId,
                        Event = h.Event,
                        UserId = h.UserId,
                        UserName = user != null ? $"{user.FirstName} {user.LastName}" : "System",
                        Timestamp = h.Timestamp
                    };
                }).ToList()
            };
        }

        public async Task<int> CreateJobAsync(JobCreateUpdateDto jobDto, int? currentUserId)
        {
            var job = new Job
            {
                CustomerId = jobDto.CustomerId,
                IsInternal = jobDto.IsInternal,
                JobTypeId = jobDto.JobTypeId,
                Caption = jobDto.Caption,
                Description = jobDto.Description,
                Priority = jobDto.Priority,
                CurrentStage = jobDto.CurrentStage,
                StartDate = jobDto.StartDate,
                Deadline = jobDto.Deadline,
                OwnerId = jobDto.OwnerId,
                ResponsibleId = jobDto.ResponsibleId,
                Period = jobDto.Period,
                RecurringMode = jobDto.RecurringMode,
                TargetEndDate = jobDto.TargetEndDate,
                DueDateDays = jobDto.DueDateDays,
                DueDateBasis = jobDto.DueDateBasis,
                IsRecurring = jobDto.IsRecurring,
                CreatedUserId = currentUserId,
                CreatedDateTime = DateTime.Now,
                UpdateDateTime = DateTime.Now,
                IsActive = true
            };

            // Add tasks if any
            if (jobDto.Tasks != null && jobDto.Tasks.Any())
            {
                foreach (var t in jobDto.Tasks)
                {
                    job.Tasks.Add(new JobTask
                    {
                        Description = t.Description,
                        IsCompleted = t.IsCompleted,
                        Sequence = t.Sequence
                    });
                }
            }
            
            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            // Log Initial History
            _context.JobHistories.Add(new JobHistory
            {
                JobId = job.Id,
                Event = "Job Created",
                Timestamp = DateTime.Now,
                UserId = currentUserId ?? 0
            });
            await _context.SaveChangesAsync();

            await _notificationService.NotifyAssignmentAsync(job.Id);
            return job.Id;
        }

        public async Task<bool> UpdateJobAsync(int id, JobCreateUpdateDto jobDto, int? currentUserId)
        {
            var existingJob = await _context.Jobs.FindAsync(id);
            if (existingJob == null) return false;

            int? oldStatusId = existingJob.CurrentStage;
            int? oldResponsibleId = existingJob.ResponsibleId;
            int oldPriority = existingJob.Priority;
            DateTime? oldDeadline = existingJob.Deadline;

            // Map properties
            existingJob.CustomerId = jobDto.CustomerId;
            existingJob.IsInternal = jobDto.IsInternal;
            existingJob.JobTypeId = jobDto.JobTypeId;
            existingJob.Caption = jobDto.Caption;
            existingJob.Description = jobDto.Description;
            existingJob.Priority = jobDto.Priority;
            existingJob.CurrentStage = jobDto.CurrentStage;
            existingJob.StartDate = jobDto.StartDate;
            existingJob.Deadline = jobDto.Deadline;
            existingJob.OwnerId = jobDto.OwnerId;
            existingJob.ResponsibleId = jobDto.ResponsibleId;
            existingJob.Period = jobDto.Period;
            existingJob.RecurringMode = jobDto.RecurringMode;
            existingJob.TargetEndDate = jobDto.TargetEndDate;
            existingJob.DueDateDays = jobDto.DueDateDays;
            existingJob.DueDateBasis = jobDto.DueDateBasis;
            existingJob.IsRecurring = jobDto.IsRecurring;
            existingJob.UpdateDateTime = DateTime.Now;
            existingJob.UpdateUserId = currentUserId;

            // Track Changes for History
            var historyEvents = new List<string>();

            // 1. Status Change
            if (oldStatusId != jobDto.CurrentStage)
            {
                var oldStatus = await _context.JobStatusMasters.FindAsync(oldStatusId ?? 0);
                var newStatus = await _context.JobStatusMasters.FindAsync(jobDto.CurrentStage ?? 0);
                historyEvents.Add($"Status changed from '{oldStatus?.StatusName ?? "New"}' to '{newStatus?.StatusName ?? "Unknown"}'");
            }

            // 2. Responsibility Change
            if (oldResponsibleId != jobDto.ResponsibleId)
            {
                var oldStaff = oldResponsibleId.HasValue ? await _context.Users.FindAsync(oldResponsibleId.Value) : null;
                var newStaff = jobDto.ResponsibleId.HasValue ? await _context.Users.FindAsync(jobDto.ResponsibleId.Value) : null;
                string oldName = oldStaff != null ? $"{oldStaff.FirstName} {oldStaff.LastName}" : "Unassigned";
                string newName = newStaff != null ? $"{newStaff.FirstName} {newStaff.LastName}" : "Unassigned";
                historyEvents.Add($"Assigned to '{newName}' (Previously '{oldName}')");
            }

            // 3. Priority Change
            if (oldPriority != jobDto.Priority)
            {
                string[] priorityMap = { "Low", "Medium", "High", "Overdue" };
                string oldP = oldPriority >= 0 && oldPriority < 4 ? priorityMap[oldPriority] : oldPriority.ToString();
                string newP = jobDto.Priority >= 0 && jobDto.Priority < 4 ? priorityMap[jobDto.Priority] : jobDto.Priority.ToString();
                historyEvents.Add($"Priority changed from '{oldP}' to '{newP}'");
            }

            // 4. Deadline Change
            if (oldDeadline != jobDto.Deadline)
            {
                string oldD = oldDeadline.HasValue ? oldDeadline.Value.ToString("dd MMM yyyy") : "None";
                string newD = jobDto.Deadline.HasValue ? jobDto.Deadline.Value.ToString("dd MMM yyyy") : "None";
                historyEvents.Add($"Deadline updated from '{oldD}' to '{newD}'");
            }

            foreach (var evt in historyEvents)
            {
                _context.JobHistories.Add(new JobHistory
                {
                    JobId = id,
                    Event = evt,
                    Timestamp = DateTime.Now,
                    UserId = currentUserId ?? 0
                });
            }

            await _context.SaveChangesAsync();

            // Trigger notification if status changed
            if (oldStatusId != jobDto.CurrentStage)
            {
                await _notificationService.NotifyStatusChangeAsync(id, oldStatusId ?? 0, jobDto.CurrentStage ?? 0);
            }

            return true;
        }

        public async Task<bool> DeleteJobAsync(int id, int? currentUserId, bool isAdmin)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return false;

            if (!isAdmin && job.OwnerId != currentUserId) return false;

            await _notificationService.NotifyStatusChangeAsync(job.Id, job.CurrentStage ?? 0, 99); // 99 = Archived

            job.IsActive = false;
            job.UpdateUserId = currentUserId;
            job.UpdateDateTime = DateTime.Now;

            _context.JobHistories.Add(new JobHistory
            {
                JobId = job.Id,
                Event = "Job Archived (Soft Delete)",
                Timestamp = DateTime.Now,
                UserId = currentUserId ?? 0
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<JobTask?> AddTaskAsync(int jobId, string description)
        {
            var job = await _context.Jobs.Include(j => j.Tasks).FirstOrDefaultAsync(j => j.Id == jobId);
            if (job == null) return null;

            var task = new JobTask
            {
                JobId = jobId,
                Description = description,
                IsCompleted = false,
                Sequence = job.Tasks.Count + 1
            };

            _context.JobTasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<bool> ToggleTaskAsync(int taskId)
        {
            var task = await _context.JobTasks.FindAsync(taskId);
            if (task == null) return false;

            task.IsCompleted = !task.IsCompleted;
            task.CompletedDate = task.IsCompleted ? DateTime.Now : null;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.JobTasks.FindAsync(taskId);
            if (task == null) return false;

            _context.JobTasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<JobComment?> AddCommentAsync(int jobId, string text, int? currentUserId)
        {
            var comment = new JobComment
            {
                JobId = jobId,
                UserId = currentUserId ?? 0,
                Text = text,
                CreatedDateTime = DateTime.Now
            };

            _context.JobComments.Add(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<bool> UpdateCommentAsync(int commentId, string text, int? currentUserId)
        {
            var comment = await _context.JobComments.FindAsync(commentId);
            if (comment == null) return false;

            // Only allow owner to edit their own comment
            if (currentUserId.HasValue && comment.UserId != currentUserId.Value) return false;

            comment.Text = text;
            comment.UpdateDateTime = DateTime.Now;
            comment.UpdateUserId = currentUserId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCommentAsync(int commentId)
        {
            var comment = await _context.JobComments.FindAsync(commentId);
            if (comment == null) return false;

            _context.JobComments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<JobStatisticsDto> GetStatisticsAsync(bool global, int? currentUserId)
        {
            var query = _context.Jobs.AsQueryable();
            if (!global)
            {
                query = query.Where(j => j.ResponsibleId == currentUserId || j.OwnerId == currentUserId);
            }

            var activeJobs = await query.Where(j => j.IsActive).ToListAsync();

            var stats = new JobStatisticsDto
            {
                TotalActive = activeJobs.Count,
                Active = activeJobs.Count(j => j.CurrentStage != 12 && j.CurrentStage != 10 && j.CurrentStage != 11),
                OnHold = activeJobs.Count(j => j.CurrentStage == 11),
                Overdue = activeJobs.Count(j => j.Deadline.HasValue && j.Deadline.Value < DateTime.Now && j.CurrentStage != 12),
                CreatedByMe = activeJobs.Count(j => j.CreatedUserId == currentUserId),
                OwnedByMe = activeJobs.Count(j => j.OwnerId == currentUserId),
                HighPriority = activeJobs.Count(j => j.Priority == 2),
                TemporaryTasks = activeJobs.Count(j => j.TemporaryAssignmentUntil.HasValue),
                TodoLater = activeJobs.Count(j => j.CurrentStage == 10),
                Completed = await query.CountAsync(j => j.CurrentStage == 12)
            };

            // Chart data
            stats.JobsByStage = activeJobs
                .GroupBy(j => j.CurrentStage)
                .Select(g => new ChartDataPoint 
                { 
                    Label = _context.JobStatusMasters.Find(g.Key ?? 0)?.StatusName ?? "Unknown",
                    Value = g.Count() 
                }).ToList();

            stats.JobsByType = activeJobs
                .GroupBy(j => j.JobTypeId)
                .Select(g => new ChartDataPoint 
                { 
                    Label = _context.TypeMasters.Find(g.Key)?.Type ?? "Unknown",
                    Value = g.Count() 
                }).ToList();

            return stats;
        }

        public async Task<bool> BulkUpdateStatusAsync(List<int> jobIds, int statusId)
        {
            var jobs = await _context.Jobs.Where(j => jobIds.Contains(j.Id)).ToListAsync();
            var newStatus = await _context.JobStatusMasters.FindAsync(statusId);
            var currentUserId = _userContext.UserId;

            foreach (var job in jobs)
            {
                int oldStatusId = job.CurrentStage ?? 0;
                var oldStatus = await _context.JobStatusMasters.FindAsync(oldStatusId);
                
                job.CurrentStage = statusId;
                job.UpdateDateTime = DateTime.Now;
                job.UpdateUserId = currentUserId;

                _context.JobHistories.Add(new JobHistory
                {
                    JobId = job.Id,
                    Event = $"Status updated to '{newStatus?.StatusName ?? "Unknown"}' (Bulk Action)",
                    Timestamp = DateTime.Now,
                    UserId = currentUserId ?? 0
                });
                
                await _notificationService.NotifyStatusChangeAsync(job.Id, oldStatusId, statusId);
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> BulkTemporaryAssignAsync(BulkTemporaryAssignmentDto payload, int? currentUserId)
        {
            var jobs = await _context.Jobs.Where(j => payload.JobIds.Contains(j.Id)).ToListAsync();
            foreach (var job in jobs)
            {
                job.OriginalResponsibleId = job.ResponsibleId;
                job.ResponsibleId = payload.StaffId;
                job.TemporaryAssignmentUntil = payload.UntilDate;
                job.TemporaryAssignmentNote = payload.Note;
                job.UpdateDateTime = DateTime.Now;

                _context.JobHistories.Add(new JobHistory
                {
                    JobId = job.Id,
                    Event = $"Temporary Assignment: {payload.Note}",
                    Timestamp = DateTime.Now,
                    UserId = currentUserId ?? 0
                });
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> BulkArchiveJobsAsync(List<int> jobIds, int? currentUserId, bool isAdmin)
        {
            var jobs = await _context.Jobs.Where(j => jobIds.Contains(j.Id)).ToListAsync();
            int count = 0;
            foreach (var job in jobs)
            {
                if (!isAdmin && job.OwnerId != currentUserId) continue;

                int oldStatusId = job.CurrentStage ?? 0;
                job.IsActive = false;
                job.UpdateUserId = currentUserId;
                job.UpdateDateTime = DateTime.Now;

                _context.JobHistories.Add(new JobHistory
                {
                    JobId = job.Id,
                    Event = "Job Archived (Bulk Action)",
                    Timestamp = DateTime.Now,
                    UserId = currentUserId ?? 0
                });
                
                await _notificationService.NotifyStatusChangeAsync(job.Id, oldStatusId, 99);
                count++;
            }
            await _context.SaveChangesAsync();
            return count;
        }

        public async Task<byte[]> ExportJobsToExcelAsync(JobFilterDto filter)
        {
            // Re-use paged retrieval without paging
            var pagedFilter = new JobFilterDto 
            { 
                SearchString = filter.SearchString,
                StatusId = filter.StatusId,
                Priority = filter.Priority,
                JobTypeId = filter.JobTypeId,
                OwnerId = filter.OwnerId,
                ResponsibleId = filter.ResponsibleId,
                CreatedUserId = filter.CreatedUserId,
                CustomerId = filter.CustomerId,
                IsActive = filter.IsActive,
                IsRecurring = filter.IsRecurring,
                IsInternal = filter.IsInternal,
                DeadlineFrom = filter.DeadlineFrom,
                DeadlineTo = filter.DeadlineTo,
                OrderBy = filter.OrderBy,
                OrderDirection = filter.OrderDirection,
                PageNumber = 1, 
                PageSize = 10000 
            };
            var result = await GetJobsPagedAsync(pagedFilter);

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Jobs");
                // Header
                worksheet.Cells[1, 1].Value = "Job ID";
                worksheet.Cells[1, 2].Value = "Caption";
                worksheet.Cells[1, 3].Value = "Customer";
                worksheet.Cells[1, 4].Value = "Status";
                worksheet.Cells[1, 5].Value = "Priority";
                worksheet.Cells[1, 6].Value = "Deadline";

                using (var range = worksheet.Cells[1, 1, 1, 6])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Data
                for (int i = 0; i < result.Items.Count; i++)
                {
                    var job = result.Items[i];
                    worksheet.Cells[i + 2, 1].Value = job.Id;
                    worksheet.Cells[i + 2, 2].Value = job.Caption;
                    worksheet.Cells[i + 2, 3].Value = job.CustomerName;
                    worksheet.Cells[i + 2, 4].Value = job.StatusName;
                    worksheet.Cells[i + 2, 5].Value = job.Priority == 2 ? "High" : (job.Priority == 1 ? "Medium" : "Low");
                    worksheet.Cells[i + 2, 6].Value = job.Deadline?.ToShortDateString();
                }

                worksheet.Cells.AutoFitColumns();
                return await package.GetAsByteArrayAsync();
            }
        }

        public async Task<bool> CloseJobAsync(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return false;

            int oldStatusId = job.CurrentStage ?? 0;
            job.CurrentStage = 12; // Completed
            job.UpdateDateTime = DateTime.Now;

            await _context.SaveChangesAsync();
            await _notificationService.NotifyStatusChangeAsync(job.Id, oldStatusId, 12);
            return true;
        }
        public async Task<bool> RevertTemporaryAssignmentAsync(int jobId, int? currentUserId)
        {
            var job = await _context.Jobs.FindAsync(jobId);
            if (job == null || !job.OriginalResponsibleId.HasValue) return false;

            var oldResponsibleId = job.ResponsibleId;
            var originalId = job.OriginalResponsibleId.Value;

            // Revert
            job.ResponsibleId = originalId;
            job.OriginalResponsibleId = null;
            job.TemporaryAssignmentUntil = null;
            job.TemporaryAssignmentNote = null;
            job.UpdateDateTime = DateTime.Now;
            job.UpdateUserId = currentUserId;

            _context.JobHistories.Add(new JobHistory
            {
                JobId = jobId,
                Event = "Temporary Assignment Revoked (Manual Revert)",
                Timestamp = DateTime.Now,
                UserId = currentUserId ?? 0
            });

            await _context.SaveChangesAsync();

            // Notify the original owner they are back on the job
            await _notificationService.NotifyAssignmentAsync(jobId);

            return true;
        }
    }
}
