using System.Security.Claims;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;
using Voyage.Services.Realtime;
using Xunit;

namespace Voyage.Services.Tests
{
    public class RealtimeTests
    {
        [Fact]
        public void GroupName_UsesTheDestinationId()
        {
            Assert.Equal("destination-7", DestinationHub.GroupName(7));
        }

        [Fact]
        public async Task LikesChangedAsync_SendsTheCountToTheDestinationGroup()
        {
            var hubContext = new FakeHubContext();
            var notifier = new ReviewActivityNotifier(hubContext);

            await notifier.LikesChangedAsync(5, 12, 3);

            var message = Assert.Single(hubContext.Messages);
            Assert.Equal("destination-5", message.Group);
            Assert.Equal(ReviewActivityNotifier.LikesChangedEvent, message.Method);
            Assert.Equal(new object?[] { 12, 3 }, message.Arguments);
        }

        [Fact]
        public async Task CommentsChangedAsync_SendsTheReviewToTheDestinationGroup()
        {
            var hubContext = new FakeHubContext();
            var notifier = new ReviewActivityNotifier(hubContext);

            await notifier.CommentsChangedAsync(5, 12);

            var message = Assert.Single(hubContext.Messages);
            Assert.Equal("destination-5", message.Group);
            Assert.Equal(ReviewActivityNotifier.CommentsChangedEvent, message.Method);
            Assert.Equal(new object?[] { 12 }, message.Arguments);
        }

        [Fact]
        public async Task JoinDestination_AddsTheConnectionToTheGroup()
        {
            var groups = new FakeGroupManager();
            var hub = CreateHub(groups);

            await hub.JoinDestination(9);

            Assert.Equal(("connection-1", "destination-9"), Assert.Single(groups.Added));
        }

        [Fact]
        public async Task LeaveDestination_RemovesTheConnectionFromTheGroup()
        {
            var groups = new FakeGroupManager();
            var hub = CreateHub(groups);

            await hub.LeaveDestination(9);

            Assert.Equal(("connection-1", "destination-9"), Assert.Single(groups.Removed));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        public async Task JoinDestination_InvalidId_Throws(int destinationId)
        {
            var groups = new FakeGroupManager();
            var hub = CreateHub(groups);

            await Assert.ThrowsAsync<HubException>(() => hub.JoinDestination(destinationId));
            Assert.Empty(groups.Added);
        }

        private static DestinationHub CreateHub(FakeGroupManager groups)
        {
            return new DestinationHub
            {
                Groups = groups,
                Context = new FakeCallerContext("connection-1")
            };
        }

        private sealed class FakeHubContext : IHubContext<DestinationHub>
        {
            public FakeHubContext()
            {
                Clients = new FakeHubClients(this);
            }

            public List<(string Group, string Method, object?[] Arguments)> Messages { get; } = new();

            public IHubClients Clients { get; }

            public IGroupManager Groups => new FakeGroupManager();
        }

        private sealed class FakeHubClients : IHubClients
        {
            private readonly FakeHubContext context;

            public FakeHubClients(FakeHubContext context)
            {
                this.context = context;
            }

            public IClientProxy All => throw new NotSupportedException();

            public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => throw new NotSupportedException();

            public IClientProxy Client(string connectionId) => throw new NotSupportedException();

            public IClientProxy Clients(IReadOnlyList<string> connectionIds) => throw new NotSupportedException();

            public IClientProxy Group(string groupName) => new FakeClientProxy(context, groupName);

            public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => throw new NotSupportedException();

            public IClientProxy Groups(IReadOnlyList<string> groupNames) => throw new NotSupportedException();

            public IClientProxy User(string userId) => throw new NotSupportedException();

            public IClientProxy Users(IReadOnlyList<string> userIds) => throw new NotSupportedException();
        }

        private sealed class FakeClientProxy : IClientProxy
        {
            private readonly FakeHubContext context;
            private readonly string group;

            public FakeClientProxy(FakeHubContext context, string group)
            {
                this.context = context;
                this.group = group;
            }

            public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default)
            {
                context.Messages.Add((group, method, args));
                return Task.CompletedTask;
            }
        }

        private sealed class FakeGroupManager : IGroupManager
        {
            public List<(string ConnectionId, string Group)> Added { get; } = new();

            public List<(string ConnectionId, string Group)> Removed { get; } = new();

            public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
            {
                Added.Add((connectionId, groupName));
                return Task.CompletedTask;
            }

            public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
            {
                Removed.Add((connectionId, groupName));
                return Task.CompletedTask;
            }
        }

        private sealed class FakeCallerContext : HubCallerContext
        {
            public FakeCallerContext(string connectionId)
            {
                ConnectionId = connectionId;
            }

            public override string ConnectionId { get; }

            public override string? UserIdentifier => null;

            public override ClaimsPrincipal? User => null;

            public override IDictionary<object, object?> Items { get; } = new Dictionary<object, object?>();

            public override IFeatureCollection Features { get; } = new FeatureCollection();

            public override CancellationToken ConnectionAborted => CancellationToken.None;

            public override void Abort()
            {
            }
        }
    }
}
