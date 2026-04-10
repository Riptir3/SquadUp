using MediatR;
using SquadUp.Features.Auth.Events;
using SquadUp.Services;

namespace SquadUp.Features.Auth.EventHandlers
{
    public class WelcomeEmailHandler : INotificationHandler<UserRegisteredEvent>
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<WelcomeEmailHandler> _logger;

        public WelcomeEmailHandler(IEmailService emailService, ILogger<WelcomeEmailHandler> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        public async Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation($">>> Processing welcome email for: {notification.Email}");

            string subject = "WELCOME TO THE SQUAD, OPERATOR";
            string body = $@"
                <div style='font-family: monospace; background-color: #020617; color: #06b6d4; padding: 20px; border: 1px solid #06b6d4;'>
                    <h1 style='text-transform: uppercase;'>[ Deployment Authorized ]</h1>
                    <p>Welcome, <strong>{notification.Username}</strong>.</p>
                    <p>Your account has been successfully initialized in the SquadUp tactical network.</p>
                    <hr style='border-color: #06b6d4;' />
                    <p style='font-size: 10px;'>This is an automated uplink. Do not reply.</p>
                </div>";

            try
            {
                await _emailService.SendEmailAsync(notification.Email, subject, body);
                _logger.LogInformation($">>> Email successfully dispatched to {notification.Email}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $">>> FAILED to send welcome email to {notification.Email}");
            }
        }
    }
}