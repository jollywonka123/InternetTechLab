using Microsoft.EntityFrameworkCore;

namespace InternetTechLab1.db;

public class SqliteManager: IDBManager
{
    private readonly AppDbContext _db;

    public SqliteManager()
    {
        _db = new AppDbContext();
        _db.Database.EnsureCreated();
    }
    
    public void ShowInfo()
    {
        var model = _db.Model;

        foreach (var entityType in model.GetEntityTypes())
        {
            Console.WriteLine($"Таблица: {entityType.GetTableName()}");

            foreach (var property in entityType.GetProperties())
            {
                Console.WriteLine($"  Column: {property.Name}, Type: {property.ClrType.Name}, Nullable: {property.IsNullable}");
            }
        }
    }
    
    public void CreateRecordToScrapingTable(string? title, string? h1, string? pText, string? firstLink)
    {
        var entity = new ScrapEntity
        {
            Title = title,
            H1 = h1,
            PText = pText,
            FirstLink = firstLink
        };

        try
        {
            _db.ScrapEntities.Add(entity);
            _db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Error while adding scraping table: \"{ex.Message}\"");
        }
    }

    public void CreateRecordToApiTable(string baseCode, string conversationCode, double rate, int timestamp)
    {
        var entity = new ExRateEntity
        {
            BaseCode = baseCode,
            ConversationCode = conversationCode,
            Rate = rate,
            Timestamp = timestamp
        };
        
        try
        {
            _db.ExRateEntities.Add(entity);
            _db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Error while adding scraping table: \"{ex.Message}\"");
        }
    }

    public void ResetTables()
    {
        _db.Database.EnsureDeleted();
        _db.Database.EnsureCreated();
    }

    public List<ScrapEntity> GetLastScrapingRecords(uint count)
    {
        var records = _db.ScrapEntities
            .OrderByDescending(u => u.Id)
            .Take((int)count)
            .ToList();
        return records;
    }
    
    
    public List<ExRateEntity> GetLastApiRecords(uint count)
    {
        var records = _db.ExRateEntities
            .OrderByDescending(u => u.Id)
            .Take((int)count)
            .ToList();
        return records;
    }
}