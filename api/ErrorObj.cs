using System.Text.Json.Serialization;

namespace InternetTechLab1.api;

public class ErrorObj: BaseRateObj
{
    [JsonPropertyName("error-type")]
    public required string Message { get; set; }
}