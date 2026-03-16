using System.Text.Json.Serialization;

namespace InternetTechLab1.api;

public class BaseRateObj
{
    [JsonPropertyName("result")]
    public required string Result { get; set; }
}