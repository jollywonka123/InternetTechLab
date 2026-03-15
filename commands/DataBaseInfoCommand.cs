using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public class DataBaseInfoCommand: BaseCommand, ICommand
{
    private readonly IDBManager _manager;

    public DataBaseInfoCommand(IDBManager manager)
    {
        _manager = manager;
    }
    
    public void Execute()
    {
        _manager.ShowInfo();
        End();
    }
}