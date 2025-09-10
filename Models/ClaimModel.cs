using System;
using System.Collections.Generic;
using System.Linq;
namespace contract_monthly_claim_system1.Models
{
    public class ClaimModel
    {
        public int Id { get; set; }               // PK
        public int LecturerUserId { get; set; }   // FK to User.Id
        public User? Lecturer { get; set; }       // navigation

        public int Year { get; set; }
        public int Month { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ClaimStatus Status { get; set; } = ClaimStatus.Draft;

        // Collections
        public List<ClaimLine> Lines { get; set; } = new();
        public List<SupportDocument> Documents { get; set; } = new();
        public List<Approval> Approvals { get; set; } = new();

        // Computed total (always derived from lines)
        public decimal TotalAmount => Lines?.Sum(l => l.Amount) ?? 0m;
    }
}
