using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLedger.Models
{
    public class SettlementResult
    {
        // Calculated totals
        public decimal TotalIncome { get; set; }
        public decimal TotalCashCollected { get; set; }

        // Hired driver related
        public decimal DriverShare { get; set; }
        public decimal OwnerCngShare { get; set; }

        // Final settlement
        public decimal NetDriverPayable { get; set; }

        // Owner profit (important for self-driven & reports)
        public decimal OwnerNetIncome { get; set; }

        // Explanation lines (VERY IMPORTANT for trust)
        public List<string> ExplanationLines { get; set; } = new();
    }
}
