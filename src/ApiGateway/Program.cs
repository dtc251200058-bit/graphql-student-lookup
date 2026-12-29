using ApiGateway.GraphQL;
using EduLookup.Contracts.Courses;
using EduLookup.Contracts.Students;

var builder = WebApplication.CreateBuilder(args);

var studentUrl = builder.Configuration["Services:Student"]
    ?? throw new InvalidOperationException("Thiếu cấu hình Services:Student");
var courseUrl = builder.Configuration["Services:Course"]
    ?? throw new InvalidOperationException("Thiếu cấu hình Services:Course");

builder.Services.AddGrpcClient<StudentGrpc.StudentGrpcClient>(o => o.Address = new Uri(studentUrl));
builder.Services.AddGrpcClient<CourseGrpc.CourseGrpcClient>(o => o.Address = new Uri(courseUrl));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddTypeExtension<StudentResolvers>()
    .AddTypeExtension<EnrollmentResolvers>()
    .AddDataLoader<StudentByIdDataLoader>()
    .AddDataLoader<CourseByIdDataLoader>()
    .AddDataLoader<EnrollmentsByStudentDataLoader>()
    // Cho phép công cụ Nitro đọc schema khi trình diễn.
    .DisableIntrospection(false);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGraphQL("/graphql");
app.Run();
