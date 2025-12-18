using SQLite;
using DriveLedger.Models;

namespace DriveLedger.Data;

public class DriveLedgerDatabase
{
    private readonly SQLiteAsyncConnection _db;

    public DriveLedgerDatabase(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<Vehicle>();
        await _db.CreateTableAsync<Driver>();
        await _db.CreateTableAsync<DailySettlement>();
        await _db.CreateTableAsync<PlatformIncome>();
        await _db.CreateTableAsync<OtherExpense>();
    }

    public SQLiteAsyncConnection DB => _db;
}
