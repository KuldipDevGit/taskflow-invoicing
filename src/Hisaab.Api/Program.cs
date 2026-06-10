var builder = WebApplication.CreateBuilder(args);

// ── Services ─────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi(); // Native .NET 10 OpenAPI; Swagger UI added in Week 4

var app = builder.Build();

// ── Pipeline ─────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Minimal health endpoint so we can verify the API is alive on Day 1.
app.MapGet("/", () => Results.Ok(new
{
    name = "Hisaab API",
    version = "0.1.0",
    status = "alive",
    week = 1,
    feature = "Project bootstrap + Sign up / Login (JWT)"
}));

app.Run();
