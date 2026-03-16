using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public class ShowScrapingRecordsCommand: BaseCommand, ICommand
{
    public ShowScrapingRecordsCommand(IDBManager manager): base(manager) {}
    
    public void Execute()
    {
        Console.Write("Enter how much records to show > ");
        var input = Console.ReadLine();
        if (!string.IsNullOrEmpty(input) && uint.TryParse(input, out uint count))
        {
            Console.Clear();
            Console.WriteLine("Last scraping records:\n");
            var apiRecords = Manager.GetLastScrapingRecords(count);
            {
                foreach (var r in apiRecords)
                {
                    Console.WriteLine($"ID > {r.Id}");
                    Console.WriteLine($"Title > {r.Title}");
                    Console.WriteLine($"H1 > {r.H1}");
                    Console.WriteLine($"Text > {r.PText}");
                    Console.WriteLine($"Last link > {r.LastLink}");
                    Console.WriteLine(new string('-', 50));
                }
            }
        }
        else
            Console.WriteLine("Error while fetching api records");
        End();
    }

    private string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
    }
}