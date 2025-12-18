using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLedger.Models
{
    public class Vehicle
    {
        [PrimaryKey, AutoIncrement]
        public int VehicleId { get; set; }

        public string VehicleNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
