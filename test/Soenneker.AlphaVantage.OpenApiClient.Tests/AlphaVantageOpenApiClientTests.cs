using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.AlphaVantage.OpenApiClient.Models;

namespace Soenneker.AlphaVantage.OpenApiClient.Tests;

public sealed class AlphaVantageOpenApiClientTests
{
    [Test]
    public async Task GeneratesQuoteRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider()) { BaseUrl = "https://alphavantage.invalid" };
        var client = new AlphaVantageOpenApiClient(adapter);
        var request = client.Tools.GLOBAL_QUOTE.ToPostRequestInformation(new GLOBAL_QUOTEInput { Symbol = "IBM" });
        await Assert.That(request.UrlTemplate).IsEqualTo("{+baseurl}/tools/GLOBAL_QUOTE");
        await Assert.That(request.HttpMethod.ToString()).IsEqualTo("POST");
    }
}
