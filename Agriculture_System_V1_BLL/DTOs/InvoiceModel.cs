using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class InvoiceModel
    {
        public int InvoiceId { get; set; }

        public int TenantId { get; set; }

        public int SalesOrderId { get; set; }

        // =========================
        // UI DISPLAY
        // =========================
        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public int StatusId { get; set; }

        public byte[] RowVersion { get; set; }
    }
}
