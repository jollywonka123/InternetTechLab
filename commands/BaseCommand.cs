namespace InternetTechLab1.commands;

public abstract class BaseCommand
{
    protected void End()
    {
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }
}