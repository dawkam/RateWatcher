
using System.Text.Json.Serialization;

public class NBPData
{
    [JsonPropertyName("table")]
    public string table { get; set; }
    [JsonPropertyName("currency")]
    public string currency { get; set; }
    [JsonPropertyName("code")]
    public string Code { get; set; }
    [JsonPropertyName("rates")]
    public NBPRate[] Rates { get; set; }
}

public class NBPRate
{
    [JsonPropertyName("no")]
    public string no { get; set; }
    [JsonPropertyName("effectiveDate")]
    public DateOnly effectiveDate { get; set; }
    [JsonPropertyName("mid")]
    public decimal Mid { get; set; }
}
