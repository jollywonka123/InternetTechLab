using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public class ResetDataBaseCommand: BaseCommand, ICommand
{
    
    private readonly IDBManager _manager;

    public ResetDataBaseCommand(IDBManager manager)
    {
        _manager = manager;
    }
    public void Execute()
    {
        _manager.ResetTables();
        Console.WriteLine("Tables successfully reseted!");
        End();
    }
}