using ConferenceTickets;
using Grpc.Core;
using Grpc.Net.Client;

if (args.Length < 2 || !int.TryParse(args[1], out var ticketCount))
{
    Console.WriteLine("Cách dùng: dotnet run -- <Tên đơn vị> <Số vé>");
    return;
}

var organization = string.Join(' ', args[0].Split(' ', StringSplitOptions.RemoveEmptyEntries));
using var channel = GrpcChannel.ForAddress(
    Environment.GetEnvironmentVariable("GRPC_SERVER") ?? "http://localhost:5000");
var client = new TicketService.TicketServiceClient(channel);

try
{
    var reply = await client.RequestTicketsAsync(
        new RequestTicketsRequest { Organization = organization, TicketCount = ticketCount },
        deadline: DateTime.UtcNow.AddSeconds(3));
    Console.WriteLine($"Mã phiếu: {reply.ReceiptCode}");
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.DeadlineExceeded)
{
    Console.WriteLine("Yêu cầu hết thời gian chờ (deadline 3 giây).");
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.InvalidArgument)
{
    Console.WriteLine($"Dữ liệu không hợp lệ: {ex.Status.Detail}");
}
catch (RpcException ex)
{
    Console.WriteLine($"Lỗi gRPC ({ex.StatusCode}): {ex.Status.Detail}");
}
