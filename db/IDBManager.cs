namespace InternetTechLab1.db;

public interface IDBManager
{
    public void ShowInfo();

    public void ResetTables();

    public List<ExRateEntity> GetLastApiRecords(uint count);

    public List<ScrapEntity> GetLastScrapingRecords(uint count);

    public void CreateRecordToApiTable(string baseCode, string conversationCode, double rate, int timestamp);

    public void CreateRecordToScrapingTable(string? title, string? h1, string? pText, string? firstLink);
}