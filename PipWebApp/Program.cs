using PipWebApp.Data;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<Database>();
builder.Services.AddSingleton<FitnessDb>();

var app = builder.Build();
// The database schema is created lazily by the first request. This keeps startup
// deterministic on local machines and on hosts with a read-only content root.

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!app.Environment.IsDevelopment() &&
    !string.Equals(Environment.GetEnvironmentVariable("DISABLE_HTTPS_REDIRECT"), "true", StringComparison.OrdinalIgnoreCase))
{
    app.UseHttpsRedirection();
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapGet("/health", (Database database, FitnessDb fitnessDb) =>
{
    fitnessDb.Initialize();
    using var connection = database.OpenConnection();
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%';";
    var tableCount = Convert.ToInt32(command.ExecuteScalar());
    return tableCount >= 13
        ? Results.Ok(new { status = "ok", database = "connected", tables = tableCount })
        : Results.StatusCode(503);
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
