using Microsoft.AspNetCore.SignalR;

namespace NguyenHuuNhatDuyRazorPages.Hubs;

// NewsHub broadcasts CRUD events to all connected clients watching the news list.
// Server calls: Clients.All.SendAsync("NewsCreated"/"NewsUpdated"/"NewsDeleted", payload)
// Client subscribes: connection.on("NewsCreated", (article) => { ... })
public class NewsHub : Hub
{
    // Clients call this to join the news list group
    public async Task JoinNewsPage()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "NewsListeners");
    }

    public async Task LeaveNewsPage()
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "NewsListeners");
    }
}
