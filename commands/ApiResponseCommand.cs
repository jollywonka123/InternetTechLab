using InternetTechLab1.db;
using RestSharp;
using System.Text.Json;
using InternetTechLab1.api;
using InternetTechLab1.api.errors;


namespace InternetTechLab1.commands;

public class ApiResponseCommand: BaseCommand, ICommand
{
    private readonly IExApiManager _apiManager;

    public ApiResponseCommand(IDBManager manager, IExApiManager apiManager) : base(manager)
    {
        _apiManager = apiManager;
    }
    
    public void Execute()
    {

        Console.WriteLine("This module gets fiat currency exchange rates");
        Console.Write("Enter BASE code > ");
        string? a = Console.ReadLine();
        Console.Write("Enter Conversation code > ");
        string? b = Console.ReadLine();

        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
        {
            Console.WriteLine("Fields cannot be empty");
            End();
            return;
        }

        try
        {
            var rates = _apiManager.GetRate(a, b);
            if (rates is ErrorObj)
            {
                Console.WriteLine($"Rates not found, reason: {((ErrorObj)rates).Message}");
            }
            else
            {
                int timestamp = ((SuccessObj)rates).Timestamp;
                string date = DateTimeOffset
                    .FromUnixTimeSeconds(timestamp)
                    .ToString();
                string baseCode = ((SuccessObj)rates).BaseCode;
                string targetCode = ((SuccessObj)rates).TargetCode;
                double conRate = ((SuccessObj)rates).ConversionRate;
                Console.WriteLine($"Successfully got exchange rate: {baseCode}/{targetCode}: {conRate} at {date}");
                
                Manager.CreateRecordToApiTable(baseCode, targetCode, conRate, timestamp);
                
            }
            
        }
        catch (DeserializingError)
        {
            Console.WriteLine("Application got unexpected response");
        }
        catch (ApiKeyError)
        {
            Console.WriteLine("Api key is not tuned");
        }
        catch (InvalidResponseError)
        {
            Console.WriteLine("Server hasn't responded");
        }
        End();
    }
}