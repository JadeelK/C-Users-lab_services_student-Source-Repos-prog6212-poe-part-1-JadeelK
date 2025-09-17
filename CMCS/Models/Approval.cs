using System;
using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class Approval
    {
        [Key]
        public int ApprovalId { get; set; }

        public int ClaimId { get; set; }
        public Claim Claim { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        [MaxLength(50)]
        public string Role { get; set; } // "Coordinator" or "Manager"

        [MaxLength(50)]
        public string Decision { get; set; } // "Approved", "Rejected"

        public string Comments { get; set; }
        public DateTime? DecidedAt { get; set; }
    }
}
