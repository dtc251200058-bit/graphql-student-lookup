using CourseService.Data;
using CourseService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CourseDb")
    ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:CourseDb");

builder.Services.AddDbContext<CourseDbContext>(o => o.UseNpgsql(connectionString));
builder.Services.AddGrpc(o => o.Interceptors.Add<DbErrorInterceptor>());
builder.Services.AddGrpcReflection();

var app = builder.Build();

await InitDatabaseAsync(app);

app.MapGrpcService<CourseGrpcService>();
app.MapGrpcReflectionService();
app.Run();

// Database có thể khởi động chậm hơn service nên cần thử lại.
static async Task InitDatabaseAsync(WebApplication app)
{
    const int maxAttempts = 10;
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CourseDbContext>();
            await db.Database.EnsureCreatedAsync();
            app.Logger.LogInformation("Course database đã sẵn sàng");
            return;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            app.Logger.LogWarning("Chưa kết nối được database (lần {Attempt}/{Max}): {Message}",
                attempt, maxAttempts, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}
