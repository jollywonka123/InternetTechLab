using InternetTechLab1.db;
using InternetTechLab1.scraper;
using InternetTechLab1.scraper.errors;

namespace InternetTechLab1.commands;

public class ScrapUrlCommand: BaseCommand, ICommand
{
    
    private readonly IScraper _scraper;

    public ScrapUrlCommand(IDBManager manager, IScraper scraper) : base(manager)
    {
        _scraper = scraper;
    }
    public void Execute()
    {
        Console.Write("Enter URL for scraping > ");
        var url = Console.ReadLine();
        
        if (string.IsNullOrEmpty(url))
        {
            Console.WriteLine("URL can't be empty");
            End();
            return;
        }
        if (!url.StartsWith("http://") && !url.StartsWith("https://"))
        {
            Console.WriteLine("Invalid URL");
            End();
            return;
        }

        try
        {
            var obj = _scraper.Scrape(url);
            Manager.CreateRecordToScrapingTable(obj.Title, obj.H1, obj.PText, obj.LastLink);
            Console.WriteLine($"URL Scraped and content was added to db: \n" +
                              $"Title > {obj.Title}\n" +
                              $"H1 > {obj.H1}\n" +
                              $"Text > {obj.PText}\n" +
                              $"Last \'href\' > {obj.LastLink}");
        }
        catch (EmptyPageError)
        {
            Console.WriteLine("Page is empty");
        }

        catch (LoadingPageError)
        {
            Console.WriteLine("Page hasn't been loaded");
        }
        End();
    }
}