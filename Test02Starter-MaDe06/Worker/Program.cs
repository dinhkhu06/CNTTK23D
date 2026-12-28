using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<TicketWorker>();
await builder.Build().RunAsync();

public sealed class TicketWorker(ILogger<TicketWorker> logger) : BackgroundService
{
    private const string QueueName = "conference.tickets";
    private IConnection? _connection;
    private IChannel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _connection = await factory.CreateConnectionAsync(stoppingToken);
                _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await _channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false,
                    autoDelete: false, arguments: null, cancellationToken: stoppingToken);
                await _channel.BasicQosAsync(0, 1, false, stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(_channel);
                consumer.ReceivedAsync += async (_, ea) =>
                {
                    try
                    {
                        var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                        var ticket = JsonSerializer.Deserialize<TicketMessage>(json)
                            ?? throw new JsonException("Nội dung JSON rỗng.");
                        if (string.IsNullOrWhiteSpace(ticket.ReceiptCode) ||
                            string.IsNullOrWhiteSpace(ticket.Organization) || ticket.TicketCount < 1)
                            throw new JsonException("Thông tin phiếu không hợp lệ.");

                        Console.WriteLine($"Đã nhận phiếu {ticket.ReceiptCode} | Đơn vị: {ticket.Organization} | Số vé: {ticket.TicketCount}");
                        await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                    }
                    catch (JsonException ex)
                    {
                        logger.LogError(ex, "Thông điệp JSON không hợp lệ; từ chối và không đưa lại hàng đợi.");
                        await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Không xử lý được phiếu; đưa lại hàng đợi.");
                        await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
                    }
                };

                await _channel.BasicConsumeAsync(QueueName, autoAck: false, consumer, stoppingToken);
                logger.LogInformation("Worker đang nghe hàng đợi {QueueName}.", QueueName);
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                logger.LogError(ex, "Không kết nối được RabbitMQ. Thử lại sau 3 giây...");
                await CleanupAsync();
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }
    }

    private async Task CleanupAsync()
    {
        if (_channel is not null) await _channel.DisposeAsync();
        if (_connection is not null) await _connection.DisposeAsync();
        _channel = null;
        _connection = null;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        await CleanupAsync();
    }

    private sealed record TicketMessage(string ReceiptCode, string Organization, int TicketCount);
}
