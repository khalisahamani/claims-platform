using Confluent.Kafka;
using System.Text.Json;

namespace Claims.Api.Messaging;

public record ClaimStatusChanged(Guid ClaimId, string ClaimNumber, string NewStatus, DateTime OccurredAt);

public class ClaimEventPublisher : IDisposable
{
    public const string Topic = "claim-events";
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<ClaimEventPublisher> _log;

    public ClaimEventPublisher(IConfiguration cfg, ILogger<ClaimEventPublisher> log)
    {
        _log = log;
        _producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = cfg["Kafka:BootstrapServers"] ?? "localhost:9092",
            MessageTimeoutMs = 5000
        }).Build();
    }

    public async Task PublishAsync(ClaimStatusChanged e)
    {
        try
        {
            // Key = claim id, so all events for one claim stay in order
            await _producer.ProduceAsync(Topic, new Message<string, string>
            {
                Key = e.ClaimId.ToString(),
                Value = JsonSerializer.Serialize(e)
            });
        }
        catch (ProduceException<string, string> ex)
        {
            // Kafka down must not break the API: the claim is already saved
            _log.LogWarning(ex, "Kafka publish failed for claim {ClaimId}", e.ClaimId);
        }
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(2));
        _producer.Dispose();
    }
}