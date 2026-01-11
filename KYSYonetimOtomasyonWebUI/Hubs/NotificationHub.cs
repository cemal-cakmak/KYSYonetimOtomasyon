using Microsoft.AspNetCore.SignalR;

namespace KYSYonetimOtomasyonWebUI.Hubs
{
    public class NotificationHub : Hub
    {
        // Kullanıcı bağlantısı grup adına eklenir (kullanıcı ID'si)
        public async Task JoinUserGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        }

        // Kullanıcı bağlantısı grup adından çıkarılır
        public async Task LeaveUserGroup(string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
        }

        // Bağlantı kurulduğunda
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        // Bağlantı kesildiğinde
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}

