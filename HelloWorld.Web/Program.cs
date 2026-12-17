using HelloWorld.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using static System.Net.WebRequestMethods;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//var apiBaseUrl = "http://api-infra-tsj.westeurope.cloudapp.azure.com/demo/"; // api-gatewayn läpi, http-url, ei onnistu https static web siten toimesta
var apiBaseUrl = "https://apim-infra-tsj.azure-api.net/demo/weatherforecast";  // suoraan apim, kun public access vielä sallittu. 

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

await builder.Build().RunAsync();
