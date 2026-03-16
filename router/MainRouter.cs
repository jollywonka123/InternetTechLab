using InternetTechLab1.api;
using InternetTechLab1.commands;
using InternetTechLab1.db;
using InternetTechLab1.scraper;

namespace InternetTechLab1.router;

public class MainRouter: IRouter
{
    private IDictionary<string, ICommand> _commands;

    public MainRouter(IDBManager manager, IExApiManager apiManager, IScraper scraper)
    {
        _commands = new Dictionary<string, ICommand>
        {
            {"1", new DataBaseInfoCommand(manager)},
            {"2", new ResetDataBaseCommand(manager)},
            {"3", new ApiResponseCommand(manager, apiManager)},
            {"4", new ScrapUrlCommand(manager, scraper)},
            {"5", new ShowApiRecordsCommand(manager)},
            {"6", new ShowScrapingRecordsCommand(manager)},
            {"0", new ExitCommand()},
        };
    }
    
    public void Invoke(string? input)
    {
        if (input == null)
            return;
        if (_commands.TryGetValue(input, out var command))
            command.Execute();
    }
}