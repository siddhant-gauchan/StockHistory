using StockHistory.Client;
using StockHistory.Client.Interface;
using StockHistory.Handler;
using StockHistory.Handler.Interface;
using StockHistory.Helper;
using StockHistory.Helper.Interface;
using StockHistory.Manager;
using StockHistory.Manager.Interface;
using StockHistory.Repository;
using StockHistory.Repository.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<IDatabaseHelper, DatabaseHelper>();
builder.Services.AddSingleton<IStockHistoryRepository, StockHistoryRepository>();
builder.Services.AddSingleton<IHttpHelper, HttpHelper>();
builder.Services.AddSingleton<IStockHistoryClient, StockHistoryClient>();
builder.Services.AddSingleton<IMoversClient, MoversClient>();
builder.Services.AddSingleton<IMoversHandler, MoversHandler>();
builder.Services.AddSingleton<IStockHistoryManager, StockHistoryManager>();
builder.Services.AddSingleton<IGapUpClient, GapUpClient>();
builder.Services.AddSingleton<IGapUpHandler, GapUpHandler>();
builder.Services.AddSingleton<ITickerSummaryRepository, TickerSummaryRepository>();
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
