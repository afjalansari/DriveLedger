using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLedger.Models
{
    public class Driver
    {
        [PrimaryKey, AutoIncrement]
        public int DriverId { get; set; }

        public string DriverName { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public int AssignedVehicleId { get; set; }

        // "Hired" or "Self"
        public string DriverType { get; set; } = "Hired";

        public bool IsActive { get; set; } = true;
    }
}
