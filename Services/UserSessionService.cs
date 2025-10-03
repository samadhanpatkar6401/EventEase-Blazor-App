using EventEase.Models;
using System.Diagnostics;

namespace EventEase.Services
{
    public class UserSessionService
    {
        public User CurrentUser { get; private set; } = new User();
        public event Action? OnChange;

        public void Login(string name, string email)
        {
            CurrentUser = new User { Name = name, Email = email, IsLoggedIn = true };
            NotifyStateChanged();
        }

        public void Logout()
        {
            CurrentUser = new User();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}