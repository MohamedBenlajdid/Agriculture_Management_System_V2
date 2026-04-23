using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class PersonModel
    {
        public int PersonId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }

        public int CountryId { get; set; }

        public bool IsActive { get; set; }
    }

    public class PersonViewModel
    {
        public int PersonId { get; set; }

        public string FullName { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }

        public string CountryName { get; set; }

        public bool IsActive { get; set; }
    }

}
