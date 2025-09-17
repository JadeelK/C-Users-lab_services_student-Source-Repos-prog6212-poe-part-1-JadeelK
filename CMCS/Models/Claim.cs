using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        public int LecturerId { get; set; }
        public Lecturer Lecturer { get; set; }

        [MaxLength(20)]
        public string PeriodMonth { get; set; } // e.g., "2025-09"

        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } // "Submitted", "Approved", etc.

        public DateTime SubmittedAt { get; set; }

        // Navigation
        public ICollection<SupportingDocument> SupportingDocuments { get; set; } = new List<SupportingDocument>();
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    }
}