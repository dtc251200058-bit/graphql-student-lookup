# EduLookup - Tra cứu dữ liệu học tập bằng GraphQL

Đề tài 19, học phần Phát triển ứng dụng phân tán.

```
Client -> GraphQL API (:5080) --gRPC--> Student Service (:5101) -> Student DB
                              --gRPC--> Course Service  (:5102) -> Course DB
```

## Yêu cầu
.NET 10 SDK, Git, Docker Desktop (từ giai đoạn 2).

## Build
    dotnet build EduLookup.slnx
