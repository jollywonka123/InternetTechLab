using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public class DataBaseInfoCommand: BaseCommand, ICommand
{
    
    public DataBaseInfoCommand(IDBManager manager): base(manager) {}
    public void Execute()
    {
        Manager.ShowInfo();
        End();
    }
}