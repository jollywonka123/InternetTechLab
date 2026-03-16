namespace InternetTechLab1.commands;

public class ExitCommand: ICommand
{
    public void Execute()
    {
        Environment.Exit(0);
    }
}