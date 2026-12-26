using Microsoft.EntityFrameworkCore;
using StudentService.Data;
using StudentService.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("StudentDb")
    ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:StudentDb");

builder.Services.AddDbContext<StudentDbContext>(o => o.UseNpgsql(connectionString));
builder.Services.AddGrpc(o => o.Interceptors.Add<DbErrorInterceptor>());
builder.Services.AddGrpcReflection();

var app = builder.Build();

await InitDatabaseAsync(app);

app.MapGrpcService<StudentGrpcService>();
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
            var db = scope.ServiceProvider.GetRequiredService<StudentDbContext>();
            await db.Database.EnsureCreatedAsync();
            app.Logger.LogInformation("Student database đã sẵn sàng");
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