using ConferenceTickets;
using Grpc.Core;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

const string QueueName = "conference.tickets";

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc();
builder.Services.AddSingleton<RabbitPublisher>();
var app = builder.Build();
app.MapGrpcService<TicketGrpcService>();
app.MapGet("/", () => "Conference ticket gRPC service is running.");
app.Run("http://0.0.0.0:5000");

public sealed class TicketGrpcService(RabbitPublisher publisher) : TicketService.TicketServiceBase
{
    public override async Task<RequestTicketsReply> RequestTickets(
        RequestTicketsRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.Organization))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Tên đơn vị không được để trống."));
        if (request.TicketCount < 1)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Số vé phải lớn hơn hoặc bằng 1."));

        var receiptCode = $"CONF-{Guid.NewGuid():N}";
        var message = new TicketMessage(receiptCode, request.Organization.Trim(), request.TicketCount);
        await publisher.PublishAsync(message, context.CancellationToken);
        return new RequestTicketsReply { ReceiptCode = receiptCode };
    }
}

public sealed record TicketMessage(string ReceiptCode, string Organization, int TicketCount);

public sealed class RabbitPublisher : IAsyncDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    public RabbitPublisher()
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        _channel.QueueDeclareAsync("conference.tickets", durable: true, exclusive: false,
            autoDelete: false, arguments: null).GetAwaiter().GetResult();
    }

    public async Task PublishAsync(TicketMessage message, CancellationToken cancellationToken)
    {
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        var properties = new BasicProperties { Persistent = true, ContentType = "application/json" };
        await _channel.BasicPublishAsync(exchange: "", routingKey: "conference.tickets",
            mandatory: true, basicProperties: properties, body: body, cancellationToken: cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _channel.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
