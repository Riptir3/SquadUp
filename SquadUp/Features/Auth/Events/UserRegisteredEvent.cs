using MediatR;

namespace SquadUp.Features.Auth.Events
{
    public class UserRegisteredEvent : INotification
    {
        public string Email { get; }
        public string Username { get; }
        public UserRegisteredEvent(string email, string username)
        {
            Email = email;
            Username = username;
        }
    }
}
