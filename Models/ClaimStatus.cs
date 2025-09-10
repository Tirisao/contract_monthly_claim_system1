namespace contract_monthly_claim_system1.Models
{
    
    
        public enum ClaimStatus
        {
            Draft,        // being edited by lecturer
            Submitted,    // submitted by lecturer, awaiting coordinator
            PreApproved,  // coordinator approved (awaiting manager)
            Approved,     // manager approved
            Rejected,     // rejected at any step
            Finalized     // optionally paid/closed
        }
    
}
