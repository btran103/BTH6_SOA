var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient("Product", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:Product"] ?? "http://localhost:5001/"
    );
});

builder.Services.AddHttpClient("Order", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:Order"] ?? "http://localhost:5002/"
    );
});

builder.Services.AddHttpClient("Report", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:Report"] ?? "http://localhost:5003/"
    );
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
