using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_Api.DTOs
{
    public class UpcomingBirthdayDto
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        
        [NotMapped]
        public int DaysUntil { get; set; }
        
        [NotMapped]
        public string Day { get; set; } = string.Empty;
        
        [NotMapped]
        public string Month { get; set; } = string.Empty;
    }
}
