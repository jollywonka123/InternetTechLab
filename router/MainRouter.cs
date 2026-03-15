using InternetTechLab1.commands;

namespace InternetTechLab1.router;

public class MainRouter: IRouter
{
    private IDictionary<string, ICommand> _commands = new Dictionary<string, ICommand>
    {
        {"1", new DataBaseInfoCommand()},
        {"2", new ResetDataBaseCommand()},
        {"3", new ApiResponseCommand()},
        {"4", new ScrapUrlCommand()},
        {"5", new ShowApiRecordsCommand()},
        {"6", new ShowScrapingRecordsCommand()},
        {"0", new ExitCommand()},
    };
    
    public void Invoke(string? input)
    {
        if (input == null)
            return;
        if (_commands.TryGetValue(input, out var command))
            command.Execute();
        else
        {
            Console.WriteLine($"Command \"{input}\" not found");
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}