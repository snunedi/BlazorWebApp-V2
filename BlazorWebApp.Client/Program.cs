using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Net.Http;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

//-----------Agregar Servicio HTTP-----------//
builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["BackendUrl"] ?? "https://localhost:7003")
    });
//--------------------------------------------//

await builder.Build().RunAsync();
