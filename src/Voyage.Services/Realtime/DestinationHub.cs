using Microsoft.AspNetCore.SignalR;

namespace Voyage.Services.Realtime
{
    public class DestinationHub : Hub
    {
        public const string Path = "/hubs/destinations";

        public static string GroupName(int destinationId)
        {
            return $"destination-{destinationId}";
        }

        public async Task JoinDestination(int destinationId)
        {
            EnsureValid(destinationId);

            await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(destinationId));
        }

        public async Task LeaveDestination(int destinationId)
        {
            EnsureValid(destinationId);

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(destinationId));
        }

        private static void EnsureValid(int destinationId)
        {
            if (destinationId <= 0)
            {
                throw new HubException("Invalid destination.");
            }
        }
    }
}
