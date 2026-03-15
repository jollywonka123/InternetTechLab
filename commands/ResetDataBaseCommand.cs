using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public class ResetDataBaseCommand: BaseCommand, ICommand
{

    public ResetDataBaseCommand(IDBManager manager): base(manager) {}
    public void Execute()
    {
        Manager.ResetTables();
        Console.WriteLine("Tables successfully reseted!");
        End();
    }
}