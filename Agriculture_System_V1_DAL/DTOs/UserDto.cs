using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }

        public int PersonId { get; set; }

        public int TenantId { get; set; }
        public string TenantName { get; set; }

        public string Username { get; set; }
        public string PasswordHash { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        // =========================
        // PERSON INFO (JOIN: People)
        // =========================
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        // =========================
        // COUNTRY INFO (LEFT JOIN)
        // =========================
        public string CountryName { get; set; }


    }

}
