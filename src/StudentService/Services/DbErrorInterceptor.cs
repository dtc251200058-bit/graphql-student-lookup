using Grpc.Core;
using Grpc.Core.Interceptors;
using Npgsql;

namespace StudentService.Services;

// Chuyển lỗi kết nối database thành mã gRPC Unavailable.
public class DbErrorInterceptor(ILogger<DbErrorInterceptor> logger) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (Exception ex) when (ex is NpgsqlException || ex.InnerException is NpgsqlException)
        {
            logger.LogError(ex, "Lỗi database khi xử lý {Method}", context.Method);
            throw new RpcException(new Status(StatusCode.Unavailable, "Student database tạm thời không truy cập được"));
        }
    }
}