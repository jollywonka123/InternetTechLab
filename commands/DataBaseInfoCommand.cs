using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public class DataBaseInfoCommand: ICommand
{
    private readonly IDBManager _manager;

    public DataBaseInfoCommand(IDBManager manager)
    {
        _manager = manager;
    }
    
    public void Execute()
    {
        _manager.ShowInfo();
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }
}