using Microsoft.EntityFrameworkCore;

namespace InternetTechLab1.db;

public class AppDbContext: DbContext
{
    public DbSet<ExRateEntity> ExRateEntities { get; set; }
    public DbSet<ScrapEntity> ScrapEntities { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=app.db");
    }
}