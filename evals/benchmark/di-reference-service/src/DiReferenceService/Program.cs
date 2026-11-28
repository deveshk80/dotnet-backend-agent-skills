using DiReferenceService.Orders;
using DiReferenceService.Reporting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReporting();
builder.Services.AddOrderProcessing();

var app = builder.Build();

app.MapGet("/orders/pending", (OrderService orders) => orders.GetPending());
app.MapGet("/reports/summary", (ReportCache cache) => cache.GetSummary());

app.Run();

public partial class Program;
