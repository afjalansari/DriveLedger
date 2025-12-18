using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace DriveLedger.Models
{
    public class OtherExpense
    {
        [PrimaryKey, AutoIncrement]
        public int OtherExpenseId { get; set; }

        // Kis settlement ka expense
        public int SettlementId { get; set; }

        // Expense ka naam (Text)
        public string ExpenseName { get; set; } = string.Empty;

        // Amount
        public decimal Amount { get; set; }
    }
}
