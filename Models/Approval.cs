namespace contract_monthly_claim_system1.Models
{
    public enum Decision
    {
        Pending,
        Approved,
        Rejected
    }
    public class Approval
    {
        public int Id { get; set; }               // PK
        public int ClaimModelId { get; set; }     // FK
        public ClaimModel? Claim { get; set; }    // navigation

        // Who made the decision
        public int ApproverUserId { get; set; }
        public User? Approver { get; set; }

        // Decision details
        public Decision Decision { get; set; } = Decision.Pending;
        public string? Comment { get; set; }
        public DateTime DecisionDate { get; set; } = DateTime.UtcNow;
    }
}
