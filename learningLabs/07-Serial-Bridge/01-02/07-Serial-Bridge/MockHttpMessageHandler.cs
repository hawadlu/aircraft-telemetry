using System.Net;
using System.Text;

namespace _07_Serial_Bridge;

public class MockHttpMessageHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var body = await request.Content!.ReadAsStringAsync();

        Console.WriteLine("=== MOCK ENDPOINT RECEIVED ===");
        Console.WriteLine(request.Method);
        Console.WriteLine(request.RequestUri);
        Console.WriteLine(body);
        Console.WriteLine("==============================");

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
                                        {
                                            "status": "accepted",
                                            "message": "Telemetry received"
                                        }
                                        """, Encoding.UTF8, "application/json")
        };
    }
}