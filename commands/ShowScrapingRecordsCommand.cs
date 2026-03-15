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
            var apiRecords = Manager.GetLastScrapingRecords(count);
            {

                Console.WriteLine("{0,-5} {1,-25} {2,-20} {3,-30} {4,-20}", "Id", "Title", "H1", "PText", "FirstLink");
                Console.WriteLine(new string('-', 110));
                foreach (var r in apiRecords)
                {
                    Console.WriteLine("{0,-5} {1,-25} {2,-20} {3,-30} {4,-20}", r.Id, 
                        Truncate(r.Title, 25), 
                        Truncate(r.H1, 20), 
                        Truncate(r.PText, 30), 
                        Truncate(r.FirstLink, 20));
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