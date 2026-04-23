using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class UserModel
    {
        public int UserId { get; set; }

        public int PersonId { get; set; }

        public int TenantId { get; set; }
        public string TenantName { get; set; }

        public string Username { get; set; }

        public string Password { get; set; } // plain input (ONLY for service layer)

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        // optional enriched data
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string PersonFullName
        {
            get
            {
                return $"{FirstName} {LastName}".Trim();
            }
        }

        public string Email { get; set; }

        public string CountryName { get; set; }
    }
}
