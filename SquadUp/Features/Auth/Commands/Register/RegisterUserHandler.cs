using Hangfire;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SquadUp.Data;
using SquadUp.Features.Auth.Events;
using SquadUp.Models;
using SquadUp.Services;

namespace SquadUp.Features.Auth.Commands.Register
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, RegisterResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly AppDbContext _context;

        public RegisterUserHandler(UserManager<ApplicationUser> userManager, IBackgroundJobClient backgroundJobClient, AppDbContext context)
        {
            _userManager = userManager;
            _backgroundJobClient = backgroundJobClient;
            _context = context;
        }

        public async Task<RegisterResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var user = new ApplicationUser { UserName = request.Username, Email = request.Email };
                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    return new RegisterResponse(false, "Failed", result.Errors.Select(e => e.Description));
                }

                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    OccurredOnUtc = DateTime.UtcNow,
                    Type = typeof(UserRegisteredEvent).Name,
                    Content = JsonConvert.SerializeObject(new UserRegisteredEvent(user.Email, user.UserName))
                };

                _context.OutboxMessages.Add(outboxMessage);
                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                _backgroundJobClient.Enqueue<IOutboxProcessor>(p => p.ProcessAsync(outboxMessage.Id));

                return new RegisterResponse(true, "Successful registration!");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken); 
                return new RegisterResponse(false, "Critical error during registration");
            }
        }
    }
}
