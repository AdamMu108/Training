namespace UsersTableFiltering.Models
{
    public class User
    {
        public int UserId { get; set; } // UserId (Primary key)
        public string UserName { get; set; } // UserName
        public string UserEmail { get; set; } // UserEmail
        public string UserPhone { get; set; } // UserPhone
        public string UserPassword { get; set; } // UserPassword
        public DateTime CreatedOn { get; set; } // CreatedOn
        public DateTime? UserLastLogInDate { get; set; } // UserLastLogInDate
        public string UserRole { get; set; } // UserRole. user or admin or customer ..etc
        public bool UserActive { get; set; } // UserActive
        public decimal RefillLimit { get; set; } // RefillLimit. user id in peach tree (accounting software)

        public string UserFullName { get; set; } // UserFullName
        public string UserMobile { get; set; } // UserMobile

        public int userCategory { get; set; } // userCategory

        public decimal Balance { get; set; } // Balance

        public bool isReseller { get; set; } // isReseller
        public int? ResellerId { get; set; } // ResellerId

        public int userCity { get; set; } // userCity

        public int? userVillage { get; set; } // userVillage

        /// <summary>
        /// The verification code for mobile devices
        /// </summary>
        public int? VerifyCode { get; set; } // VerifyCode

        /// <summary>
        /// The expiration date of the Verification code
        /// </summary>
        public DateTime? VerifyExpireDate { get; set; }

        /// <summary>
        /// The 2fa auth is enabled for this user
        /// </summary>
        public bool Enable2FactorAuth { get; set; }

        /// <summary>
        /// The count of failed logins in a period of time
        /// </summary>
        public int FailedLogin { get; set; }
        
        /// <summary>
        /// The time in which the last failed login was in
        /// </summary>
        public DateTime? LastFailedLoginTime { get; set; }

        /// <summary>
        /// Whatsapp numbers to be used to send 2fa auth
        /// </summary>
        public string WhatsappNos { get; set; }

        // Computed property for display
        public decimal DeptBalance => RefillLimit - Balance;
    }
}
