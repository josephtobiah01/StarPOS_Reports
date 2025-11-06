using StarPOS_WebAPI.Models.Repository;
using System.Text.Json.Serialization;
using Dapper;

var builder = WebApplication.CreateSlimBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(58646, listenOptions =>
    {
        listenOptions.UseHttps(); // Enable HTTPS
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Add JSON serialization options if needed
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<DailySummaryRepository>();
builder.Services.AddScoped<SalesRepository>();
builder.Services.AddScoped<ProfitRepository>();
builder.Services.AddScoped<DiscountsPromotionsRepository>();
builder.Services.AddScoped<HourlyTotals7DaySummaryRepository>();
builder.Services.AddScoped<BestWorstSellersRepository>();
builder.Services.AddScoped<StockValuationRepository>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

