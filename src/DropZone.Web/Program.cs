using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DropZone.Web;
using DropZone.Web.Audio;
using DropZone.Web.Display;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<AudioPlayer>();
builder.Services.AddScoped<BrowserFullscreen>();
builder.Services.AddScoped<BrowserTouch>();

await builder.Build().RunAsync();
