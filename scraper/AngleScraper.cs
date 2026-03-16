using AngleSharp;
using AngleSharp.Dom;
using InternetTechLab1.scraper.errors;

namespace InternetTechLab1.scraper;

public class AngleScraper: IScraper
{
    public ScrapObj Scrape(string url)
    {
        var config = Configuration.Default.WithDefaultLoader();
        var context = BrowsingContext.New(config);
        
        IDocument? document = null;

        try
        {
            document = context
                .OpenAsync(url)
                .GetAwaiter()
                .GetResult();
        }
        catch
        {
            throw new LoadingPageError();
        }

        if (document.Body == null)
        {
            throw new EmptyPageError();
        }
        
        
        var title = document.Title;
        
        var h1 = document.QuerySelector("h1")?.TextContent;
        
        var p = document.QuerySelector("p")?.TextContent;

        var links = document.QuerySelectorAll("a")
            .Select(a => a.GetAttribute("href"));
        
        var href = links.LastOrDefault();

        return new ScrapObj
        {
            Title = title,
            H1 = h1,
            PText = p,
            LastLink = href,
        };
    }
}