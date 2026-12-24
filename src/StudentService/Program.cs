var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc();

var app = builder.Build();
// Các gRPC service sẽ được đăng ký ở giai đoạn sau.
app.Logger.LogInformation("StudentService đang khởi động");
app.Run();
