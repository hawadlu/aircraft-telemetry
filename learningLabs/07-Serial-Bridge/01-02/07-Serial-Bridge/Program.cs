using System.Net.Http;
using System.Text;
using System.Text.Json;
using _07_Serial_Bridge;
using DotnetTelemetrySchema;

// Fake API endpoint
using var client = new HttpClient(new MockHttpMessageHandler());
const string apiUrl = "https://postTelemetry";


var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

int lastSeqReceived = 0;

// Start reading in the data
foreach (string line in File.ReadLines("testData.ndjson"))
{
    try
    {
        TelemetryDataPoint? telemetryDataPoint = JsonSerializer.Deserialize<TelemetryDataPoint>(line, options);
    
        if (telemetryDataPoint != null)
        {
            await SendTelemetryAsync(client, apiUrl, line);
            lastSeqReceived = telemetryDataPoint.Seq;
        }
    }
    catch (JsonException jsonException)
    {
        Console.WriteLine($"Error reading telemetry data point: {line}");
        Console.WriteLine(jsonException.Message);
        Console.WriteLine("Last seq received: " + lastSeqReceived);
    }
}


static async Task SendTelemetryAsync(
    HttpClient client,
    string apiUrl,
    string line)
{
    // Everything looks good. Pass the point on
    using var content = new StringContent(
        line,
        Encoding.UTF8,
        "application/json");
        
    try
    {
        using var response = await client.PostAsync(apiUrl, content);

        Console.WriteLine($"Status Code: {(int)response.StatusCode}");

        var responseBody = await response.Content.ReadAsStringAsync();
        Console.WriteLine(responseBody);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Request failed: {ex.Message}");
    }
}