namespace contract_monthly_claim_system1.Models
{
    public class SupportDocument
    {
        public int Id { get; set; }               // PK
        public int ClaimModelId { get; set; }     // FK
        public ClaimModel? Claim { get; set; }    // navigation

        public string FileName { get; set; } = "";
        public string ContentType { get; set; } = "";
        public string? FilePath { get; set; }     // where file is stored (if used)
        public int UploadedByUserId { get; set; } // FK
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
