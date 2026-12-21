// Entry point: registers services, configures the request pipeline and starts the API.

var builder = WebApplication.CreateBuilder(args);

// Services the app can use (dependency injection)
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

// API description, only when running locally
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// GET /health returns "Healthy" so Azure and the pipeline can check the app is up
app.MapHealthChecks("/health");

app.Run();