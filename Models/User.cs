using System.ComponentModel.DataAnnotations;

namespace contract_monthly_claim_system1.Models
{

    public enum UserRole
    {
        Lecturer,
        Coordinator,
        Manager
    }


    public class User
        {
            public int Id { get; set; } // PK

            [Required, StringLength(50)]
            public string FirstName { get; set; } = "";

            [Required, StringLength(50)]
            public string LastName { get; set; } = "";

            [Required, EmailAddress]
            public string Email { get; set; } = "";

            // for prototype: store hashed password or placeholder
            public string PasswordHash { get; set; } = "";

            public UserRole Role { get; set; } = UserRole.Lecturer;

            // Navigation: user -> many claims
            public List<ClaimModel> Claims { get; set; } = new();

            // convenience
            public string FullName => $"{FirstName} {LastName}";
        }
}
