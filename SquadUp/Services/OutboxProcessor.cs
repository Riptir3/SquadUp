using MediatR;
using Newtonsoft.Json;
using SquadUp.Data;
using SquadUp.Features.Auth.Events;

namespace SquadUp.Services
{
    public interface IOutboxProcessor
    {
        Task ProcessAsync(Guid messageId);
    }
    public class OutboxProcessor : IOutboxProcessor
    {
        private readonly IServiceProvider _serviceProvider;

        public OutboxProcessor(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task ProcessAsync(Guid messageId)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var message = await context.OutboxMessages.FindAsync(messageId);

            if (message == null || message.ProcessedOnUtc != null) return;

            var userEvent = JsonConvert.DeserializeObject<UserRegisteredEvent>(message.Content);

            await mediator.Publish(userEvent);

            message.ProcessedOnUtc = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }
}
