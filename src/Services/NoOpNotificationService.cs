using COMPASS.Interfaces;
using COMPASS.Models;
using COMPASS.Tools;

namespace COMPASS.Services
{
    // TODO Phase 3: replace with an Avalonia-based notification window/toast.
    // Registered for now so App.Container.ResolveKeyed<INotificationService>(...) doesn't
    // throw during the foundation phase, while the real WPF NotificationWindow is parked.
    public class NoOpNotificationService : INotificationService
    {
        public void Show(Notification notification) => Logger.Info($"[Notification] {notification.Title}: {notification.Body}");
    }
}
