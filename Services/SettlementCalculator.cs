using System;
using System.Collections.Generic;
using System.Text;
using DriveLedger.Models;

namespace DriveLedger.Services;

public static class SettlementCalculator
{
    public static SettlementResult Calculate(
        string driverType,
        List<PlatformIncome> platformIncomes,
        decimal cngAmount,
        decimal tollParkingAmount,
        List<OtherExpense> otherExpenses)
    {
        var result = new SettlementResult();

        // -----------------------------
        // 1️⃣ TOTAL INCOME
        // -----------------------------
        result.TotalIncome = platformIncomes.Sum(p => p.OperatorBill);
        result.ExplanationLines.Add(
            $"Total Income = Sum of all Operator Bills = {result.TotalIncome}");

        // -----------------------------
        // 2️⃣ TOTAL CASH COLLECTED
        // -----------------------------
        result.TotalCashCollected = platformIncomes.Sum(p => p.CashCollected);
        result.ExplanationLines.Add(
            $"Total Cash Collected = Sum of all Cash = {result.TotalCashCollected}");

        // -----------------------------
        // 3️⃣ DRIVER TYPE LOGIC
        // -----------------------------
        if (driverType == "Hired")
        {
            CalculateForHiredDriver(
                result,
                cngAmount,
                tollParkingAmount,
                otherExpenses
            );
        }
        else // Self Driven
        {
            CalculateForSelfDriven(
                result,
                cngAmount,
                tollParkingAmount,
                otherExpenses
            );
        }

        return result;
    }

    // =========================================================
    // HIRED DRIVER LOGIC
    // =========================================================
    private static void CalculateForHiredDriver(
        SettlementResult result,
        decimal cngAmount,
        decimal tollParkingAmount,
        List<OtherExpense> otherExpenses)
    {
        // 4️⃣ DRIVER SHARE (50%)
        result.DriverShare = result.TotalIncome * 0.50m;
        result.ExplanationLines.Add(
            $"Driver Share = 50% of {result.TotalIncome} = {result.DriverShare}");

        // 5️⃣ OWNER CNG SHARE (50%)
        result.OwnerCngShare = cngAmount * 0.50m;
        result.ExplanationLines.Add(
            $"Owner CNG Share = 50% of {cngAmount} = {result.OwnerCngShare}");

        // 6️⃣ FINAL SETTLEMENT
        result.NetDriverPayable =
            result.DriverShare
            - result.TotalCashCollected
            + result.OwnerCngShare;

        result.ExplanationLines.Add(
            $"Net Driver Payable = Driver Share ({result.DriverShare}) " +
            $"- Cash Collected ({result.TotalCashCollected}) " +
            $"+ Owner CNG Share ({result.OwnerCngShare}) " +
            $"= {result.NetDriverPayable}");

        // Owner net income (reports purpose)
        var ownerOtherExpenses = otherExpenses.Sum(e => e.Amount);

        result.OwnerNetIncome =
            result.TotalIncome
            - result.DriverShare
            - result.OwnerCngShare
            - ownerOtherExpenses
            - tollParkingAmount;

        result.ExplanationLines.Add(
            $"Owner Net Income = Total Income ({result.TotalIncome}) " +
            $"- Driver Share ({result.DriverShare}) " +
            $"- Owner CNG Share ({result.OwnerCngShare}) " +
            $"- Other Expenses ({ownerOtherExpenses}) " +
            $"- Toll/Parking ({tollParkingAmount})");
    }

    // =========================================================
    // SELF DRIVEN LOGIC
    // =========================================================
    private static void CalculateForSelfDriven(
        SettlementResult result,
        decimal cngAmount,
        decimal tollParkingAmount,
        List<OtherExpense> otherExpenses)
    {
        var otherExpenseTotal = otherExpenses.Sum(e => e.Amount);

        result.DriverShare = result.TotalIncome;
        result.NetDriverPayable = 0;

        result.OwnerNetIncome =
            result.TotalIncome
            - cngAmount
            - tollParkingAmount
            - otherExpenseTotal;

        result.ExplanationLines.Add(
            $"Self Driven: Owner keeps 100% income = {result.TotalIncome}");

        result.ExplanationLines.Add(
            $"Owner Net Income = {result.TotalIncome} " +
            $"- CNG ({cngAmount}) " +
            $"- Toll/Parking ({tollParkingAmount}) " +
            $"- Other Expenses ({otherExpenseTotal}) " +
            $"= {result.OwnerNetIncome}");
    }
}
