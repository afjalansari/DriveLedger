using System.Collections.ObjectModel;
using System.Windows.Input;
using DriveLedger.Models;
using DriveLedger.Services;

namespace DriveLedger.ViewModels;

public class DailySettlementViewModel : BaseViewModel
{
    public DateTime SettlementDate { get; set; } = DateTime.Today;

    public decimal CngAmount { get; set; }
    public decimal TollParkingAmount { get; set; }

    public ObservableCollection<PlatformIncome> PlatformIncomes { get; set; }
        = new();

    public ObservableCollection<OtherExpense> OtherExpenses { get; set; }
        = new();

    private SettlementResult _result;
    public SettlementResult Result
    {
        get => _result;
        set { _result = value; OnPropertyChanged(); }
    }

    public ICommand AddPlatformCommand { get; }
    public ICommand RemovePlatformCommand { get; }

    public ICommand AddExpenseCommand { get; }
    public ICommand RemoveExpenseCommand { get; }

    public ICommand CalculateCommand { get; }

    public DailySettlementViewModel()
    {
        // Default one platform row
        PlatformIncomes.Add(new PlatformIncome());

        AddPlatformCommand = new Command(() =>
        {
            PlatformIncomes.Add(new PlatformIncome());
            Recalculate();
        });

        RemovePlatformCommand = new Command<PlatformIncome>(item =>
        {
            if (item != null)
                PlatformIncomes.Remove(item);
            Recalculate();
        });

        AddExpenseCommand = new Command(() =>
        {
            OtherExpenses.Add(new OtherExpense());
            Recalculate();
        });

        RemoveExpenseCommand = new Command<OtherExpense>(item =>
        {
            if (item != null)
                OtherExpenses.Remove(item);
            Recalculate();
        });

        CalculateCommand = new Command(Recalculate);
    }

    private void Recalculate()
    {
        Result = SettlementCalculator.Calculate(
            driverType: "Hired", // abhi hardcoded, baad me dropdown
            platformIncomes: PlatformIncomes.ToList(),
            cngAmount: CngAmount,
            tollParkingAmount: TollParkingAmount,
            otherExpenses: OtherExpenses.ToList()
        );
    }
}
