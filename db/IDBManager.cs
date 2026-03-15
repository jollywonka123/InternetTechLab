namespace InternetTechLab1.db;

public interface IDBManager
{
    public void ShowInfo();

    public void ResetTables();

    public List<ExRateEntity> GetLastApiRecords(uint count);

    public List<ScrapEntity> GetLastScrapingRecords(uint count);
}