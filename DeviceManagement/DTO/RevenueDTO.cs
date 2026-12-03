using System;

namespace DeviceManagement.DTO
{
    public class RevenueDTO
    {
        public DateTime ReportDate { get; set; }

        public long TotalSold { get; set; }

        public decimal Revenue { get; set; }
    }
}