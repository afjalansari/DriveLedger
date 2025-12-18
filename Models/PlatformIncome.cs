using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLedger.Models
{
    public class PlatformIncome
    {
        [PrimaryKey, AutoIncrement]
        public int SettlementId { get; set; }

        // Kis date ka hisaab
        public DateTime SettlementDate { get; set; }

        // Kaun si gaadi
        public int VehicleId { get; set; }

        // Kaun sa driver
        public int DriverId { get; set; }

        // Driver type snapshot (Hired / Self)
        // IMPORTANT: settlement ke baad change nahi hona chahiye
        public string DriverType { get; set; } = "Hired";

        // FULL RIDE VALUE (THIS IS INCOME)
        public decimal OperatorBill { get; set; }

        // Physical cash collected
        public decimal CashCollected { get; set; }

        // Total CNG expense (full amount)
        public decimal CngAmount { get; set; }

        // Toll + Parking (OWNER ONLY)
        public decimal TollParkingAmount { get; set; }

        // Auto calculated – Sum of operator bills
        public decimal TotalIncome { get; set; }

        // Auto calculated – Sum of cash collected
        public decimal TotalCashCollected { get; set; }

        // Final result (can be + or -)
        public decimal NetDriverPayable { get; set; }

        // Owner ka final profit (mainly for self-driven & reports)
        public decimal OwnerNetIncome { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Soft delete (kabhi record gayab nahi hoga)
        public bool IsDeleted { get; set; } = false;
    }
}
