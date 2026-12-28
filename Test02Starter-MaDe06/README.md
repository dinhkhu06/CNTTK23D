# Bài kiểm tra số 2 — Mã đề 06: Cấp vé hội thảo

## Yêu cầu môi trường
- .NET 10 SDK
- RabbitMQ đang chạy trên `localhost` (cổng AMQP mặc định 5672)

Các thư viện NuGet được khôi phục từ nguồn chính thức `nuget.org` khi chạy `dotnet restore`. Mở `Test02Starter.slnx` bằng VS Code hoặc Visual Studio.

## Build
Chạy tại thư mục `Test02Starter`:

```bash
dotnet restore Test02Starter.slnx
dotnet build Test02Starter.slnx --no-restore
```

## Chạy thử
Mở 3 terminal tại thư mục `Test02Starter`:

Terminal 1 — chạy worker trước (worker tự khai báo queue nên có thể chạy trước server):

```bash
dotnet run --project Worker
```

Terminal 2 — chạy dịch vụ gRPC:

```bash
dotnet run --project Server
```

Terminal 3 — gửi yêu cầu cấp vé:

```bash
dotnet run --project Client -- "Trường Đại học A" 5
```

Client gọi `RequestTickets` với deadline 3 giây. Server kiểm tra dữ liệu, sinh mã phiếu, gửi JSON qua default exchange với routing key `conference.tickets`, rồi mới trả mã phiếu. Worker nhận thủ công (manual ack), ghi phiếu ra console rồi ack; JSON lỗi bị nack với `requeue=false`.

Mặc định gRPC lắng nghe tại `http://localhost:5000`. Có thể đổi địa chu loời chủ client cại bới chỉ trường `GSPC_SERVER`.