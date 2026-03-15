using InternetTechLab1.db;

namespace InternetTechLab1.commands;

public class ShowApiRecordsCommand: BaseCommand, ICommand
{
    
    private readonly IDBManager _manager;

    public ShowApiRecordsCommand(IDBManager manager)
    {
        _manager = manager;
    }
    public void Execute()
    {
        Console.Write("Enter how much records to show > ");
        var input = Console.ReadLine();
        if (!string.IsNullOrEmpty(input) && uint.TryParse(input, out uint count))
        {
            var apiRecords = _manager.GetLastApiRecords(count);
            {

                Console.WriteLine("{0,-5} {1,-8} {2,-8} {3,10} {4,10}", "Id", "Base", "Conv", "Rate", "Timestamp");
                Console.WriteLine(new string('-', 50));
                foreach (var r in apiRecords)
                {
                    Console.WriteLine("{0,-5} {1,-8} {2,-8} {3,10:F4} {4,10}", r.Id, r.BaseCode, r.ConversationCode,
                        r.Rate, r.Timestamp);
                }
            }
        }
        else
            Console.WriteLine("Error while fetching api records");
        End();
    }
}