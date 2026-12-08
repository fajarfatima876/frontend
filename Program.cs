using J_PTrading.cs;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<JPTrading.Services.VehicleService>();
builder.Services.AddSingleton<JPTrading.Services.SheetService>();
builder.Services.AddSingleton<JPTrading.Services.AuthService>();
builder.Services.AddSingleton<JPTrading.Services.NotificationService>();
builder.Services.AddSingleton<JPTrading.Services.BankService>();
builder.Services.AddSingleton<JPTrading.Services.OrderService>();
builder.Services.AddSingleton<JPTrading.Services.ReviewService>();
builder.Services.AddSingleton<JPTrading.Services.InquiryService>();
await builder.Build().RunAsync();
