using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public abstract class BaseCommand
{
    
    protected readonly IDBManager Manager;
    protected void End()
    {
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }

    public BaseCommand(IDBManager manager)
    {
        Manager = manager;
    }
}