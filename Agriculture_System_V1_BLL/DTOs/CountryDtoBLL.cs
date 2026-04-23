using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class CountryModel
    {
        public int CountryId { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public string PhoneCode { get; set; }

        public bool IsActive { get; set; }
    }
}
