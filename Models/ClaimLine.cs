namespace contract_monthly_claim_system1.Models
{
    public class ClaimLine
    {
        public int Id { get; set; }               // PK
        public int ClaimModelId { get; set; }     // FK to ClaimModel.Id
        public ClaimModel? Claim { get; set; }    // navigation (optional)

        public DateTime ActivityDate { get; set; } = DateTime.UtcNow;
        public decimal Hours { get; set; } = 0m;
        public decimal Rate { get; set; } = 0m;

        // Optional descriptive notes (e.g., "Lecture: Software Eng 101")
        public string Notes { get; set; } = "";

        // Calculated amount for this line (Hours * Rate)
        public decimal Amount => Hours * Rate;
    }
}
