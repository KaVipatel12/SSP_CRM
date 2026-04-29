using CRM_Api.Data;
using CRM_Api.Helpers;
using CRM_Api.Models.Entities.Operations;
using CRM_Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CRM_Api.Workers
{
    /// <summary>
    /// Background worker that auto-creates the next period for recurring jobs.
    /// 
    /// Logic (matching legacy system):
    /// 1. Find all recurring jobs where RecurringMode is set.
    /// 2. If TargetEndDate is NULL → job recurs forever.
    ///    If TargetEndDate has a value → job stops recurring after that date.
    /// 3. Calculate the current period's end based on StartDate + RecurringMode.
    /// 4. The new period's Deadline is calculated from DueDateDays + DueDateBasis
    ///    (matching the old system's DueMode + DueDuration logic).
    /// </summary>
    public class JobRecurringWorker : BackgroundService
    {
        private readonly ILogger<JobRecurringWorker> _logger;
        private readonly IServiceProvider _serviceProvider;

        public JobRecurringWorker(
            ILogger<JobRecurringWorker> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Job Recurring Auto-Creation Worker running.");

            // Poll every 30 seconds for TESTING (change to 24 hours in production)
            using PeriodicTimer timer = new(TimeSpan.FromHours(24));

            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    await ProcessRecurringJobs(stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Job Recurring Worker is stopping.");
            }
        }

        private async Task ProcessRecurringJobs(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var now = DateTime.Now;
                _logger.LogInformation($"[Worker] Starting check at {now}. Searching for jobs with NextAutoCreateDate <= {now}");

                // Optimized Filter: Only pull jobs that are actually due for auto-creation TODAY and are still ACTIVE
                var recurringJobs = await dbContext.Jobs
                    .Include(j => j.Tasks)
                    .Include(j => j.Customer)
                    .Include(j => j.JobType)
                    .Where(j => j.IsActive
                             && j.IsRecurring 
                             && j.RecurringMode != null 
                             && j.NextAutoCreateDate != null 
                             && j.NextAutoCreateDate <= now
                             && j.Customer != null
                             && j.Customer.IsActive != false
                             && j.Customer.IsArchived != true
                             && j.Customer.IsArchived == false)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation($"[Worker] Found {recurringJobs.Count} jobs that meet the initial trigger criteria.");

                int createdCount = 0;

                foreach (var triggerJob in recurringJobs)
                {
                    _logger.LogInformation($"[Worker] Processing Trigger Job ID {triggerJob.Id}: '{triggerJob.Caption}'");
                    var currentSourceJob = triggerJob;
                    var baseJob = triggerJob; 

                    while (true)
                    {
                        // 1. Calculate when the CURRENT period ends
                        DateTime periodEnd = JobScheduleHelper.CalculatePeriodEnd(currentSourceJob.StartDate!.Value, currentSourceJob.RecurringMode!);
                        _logger.LogInformation($"[Worker]   Current Period End for ID {currentSourceJob.Id}: {periodEnd:dd MMM yyyy}");

                        // 2. Only process if the period end is within the next 2 days (or in the past)
                        if (periodEnd > now.AddDays(2)) 
                        {
                            _logger.LogInformation($"[Worker]   Skipping: Period end {periodEnd:dd MMM yyyy} is too far in the future (> now + 2 days).");
                            break;
                        }

                        // 3. Check for TargetEndDate
                        DateTime nextPeriodStart = periodEnd.AddDays(1);
                        if (baseJob.TargetEndDate.HasValue && nextPeriodStart > baseJob.TargetEndDate.Value) 
                        {
                            _logger.LogInformation($"[Worker]   Stopping: Next period start {nextPeriodStart:dd MMM yyyy} exceeds TargetEndDate {baseJob.TargetEndDate.Value:dd MMM yyyy}.");
                            break;
                        }

                        // 4. Check if the next period already exists in the chain
                        var nextInChain = await dbContext.Jobs
                            .FirstOrDefaultAsync(j => j.ParentJobId == currentSourceJob.Id, cancellationToken);

                        if (nextInChain != null)
                        {
                            _logger.LogInformation($"[Worker]   Found next in chain: ID {nextInChain.Id}. Moving pointer.");
                            currentSourceJob = nextInChain;
                            continue;
                        }

                        _logger.LogInformation($"[Worker]   No child found for ID {currentSourceJob.Id}. Proceeding to CREATE next period.");

                        DateTime nextPeriodEnd = JobScheduleHelper.CalculatePeriodEnd(nextPeriodStart, baseJob.RecurringMode!);
                        DateTime? nextDeadline = JobScheduleHelper.CalculateDeadline(nextPeriodStart, baseJob.DueDateDays, baseJob.DueDateBasis);

                        // --- Smart Captioning Logic ---
                        // Strictly use the [Period] - [Type] format for all recurring iterations.
                        string mode = baseJob.RecurringMode?.ToLower() ?? "yearly";
                        string typeStr = baseJob.JobType?.Type ?? "Job";
                        string periodStr = nextPeriodStart.Year.ToString();

                        if (mode == "monthly")
                        {
                            periodStr = $"{nextPeriodStart:MMM yyyy}"; 
                        }
                        else if (mode == "quarterly")
                        {
                            int quarter = (nextPeriodStart.Month + 2) / 3;
                            periodStr = $"Q{quarter} {nextPeriodStart.Year}"; 
                        }
                        else if (mode == "weekly")
                        {
                            periodStr = $"Wk {nextPeriodStart:dd/MM/yyyy}";
                        }
                        else if (mode == "fortnightly")
                        {
                            periodStr = $"F/N {nextPeriodStart:dd/MM/yyyy}"; 
                        }

                        string newCaption = $"{periodStr} - {typeStr}";

                        // If the previous job had a temporary assignment that covers this new period, 
                        // propagate it. If the window has expired, revert to the original owner.
                        int? assignedResponsibleId = baseJob.ResponsibleId;
                        int? originalResponsibleId = baseJob.OriginalResponsibleId;
                        DateTime? tempUntil = baseJob.TemporaryAssignmentUntil;

                        if (baseJob.OriginalResponsibleId.HasValue && baseJob.TemporaryAssignmentUntil.HasValue)
                        {
                            if (nextPeriodStart > baseJob.TemporaryAssignmentUntil.Value)
                            {
                                // Window expired! Revert to original owner
                                assignedResponsibleId = baseJob.OriginalResponsibleId.Value;
                                originalResponsibleId = null;
                                tempUntil = null;
                            }
                            else
                            {
                                // Still within window! Keep temp assignee and propagate fields
                                assignedResponsibleId = baseJob.ResponsibleId;
                                originalResponsibleId = baseJob.OriginalResponsibleId;
                                tempUntil = baseJob.TemporaryAssignmentUntil;
                            }
                        }

                        var newJob = new Job
                        {
                            CustomerId = baseJob.CustomerId,
                            JobTypeId = baseJob.JobTypeId,
                            Caption = newCaption,
                            Description = baseJob.Description,
                            Priority = baseJob.Priority,
                            CurrentStage = 1, // Not Yet In
                            StartDate = nextPeriodStart,
                            Deadline = nextDeadline,
                            OwnerId = baseJob.OwnerId,
                            ResponsibleId = assignedResponsibleId,
                            OriginalResponsibleId = originalResponsibleId,
                            TemporaryAssignmentUntil = tempUntil,
                            IsActive = true,
                            IsRecurring = true,
                            RecurringMode = baseJob.RecurringMode,
                            Period = (currentSourceJob.Period ?? 1) + 1,
                            ParentJobId = currentSourceJob.Id,
                            DueDateDays = baseJob.DueDateDays,
                            DueDateBasis = baseJob.DueDateBasis,
                            NextAutoCreateDate = JobScheduleHelper.CalculateNextCreationDate(nextPeriodStart, baseJob.RecurringMode!)
                        };

                        dbContext.Jobs.Add(newJob);
                        await dbContext.SaveChangesAsync(cancellationToken);
                        _logger.LogInformation($"[Worker]   SUCCESS: Created new Job ID {newJob.Id} for next period.");

                        dbContext.JobHistories.Add(new JobHistory
                        {
                            JobId = newJob.Id,
                            Event = (assignedResponsibleId != baseJob.OriginalResponsibleId && baseJob.OriginalResponsibleId.HasValue)
                                ? $"Auto-created with Temporary Assignment (Covering for Staff ID {baseJob.OriginalResponsibleId})"
                                : $"Auto-created from previous period (Job ID {currentSourceJob.Id}, Period {currentSourceJob.Period ?? 1})"
                        });

                        // --- Send Notification ---
                        // Ensure the assigned person (temp or primary) gets the assignment email
                        var notificationService = scope.ServiceProvider.GetRequiredService<IJobNotificationService>();
                        await notificationService.NotifyAssignmentAsync(newJob.Id);
                        _logger.LogInformation($"[Worker]   Notification queued for Job ID {newJob.Id}.");

                        // IMPORTANT: Clear the trigger date from the PREVIOUS job
                        // (triggerJob is the master, but currentSourceJob is the link we just processed)
                        currentSourceJob.NextAutoCreateDate = null;
                        
                        createdCount++;
                        // MOVE THE POINTER to the newly created job for the next cycle
                        currentSourceJob = newJob;
                        
                        await dbContext.SaveChangesAsync(cancellationToken);
                        _logger.LogInformation($"[Worker]   Iteration pointer advanced. Ready for next cycle or sleep.");
                        
                        if (createdCount > 50) break; 
                    }
                }

                if (createdCount > 0)
                {
                    await dbContext.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation($"Successfully created {createdCount} new recurring job periods.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during recurring job auto-creation.");
            }
        }
    }
}
