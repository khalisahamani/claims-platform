using Confluent.Kafka;

namespace Claims.Api.Messaging;

// Runs in the background, reads claim events, and "notifies" the claimant (logs for now)
public class ClaimNotificationConsumer(IConfiguration cfg, ILogger<ClaimNotificationConsumer> log) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken ct) => Task.Run(() =>
    {
        using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = cfg["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = "claim-notifier",
            AutoOffsetReset = AutoOffsetReset.Earliest
        }).Build();

        consumer.Subscribe(ClaimEventPublisher.Topic);

        while (!ct.IsCancellationRequested)
        {
            try
            {
                var msg = consumer.Consume(ct);
                log.LogInformation("NOTIFY claimant -> {Event}", msg.Message.Value);
            }
            catch (OperationCanceledException) { break; }
            catch (ConsumeException ex) { log.LogWarning("Consume error: {Reason}", ex.Error.Reason); }
        }
        consumer.Close();
    }, ct);
}