using System;
using System.Linq;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using static NextGenSoftware.Holochain.HoloNET.Client.Tests.FakeConductorAdminTests;

namespace NextGenSoftware.Holochain.HoloNET.Client.Tests
{
    /// <summary>What a client does when an established connection drops: it connects again a limited number of times.</summary>
    public class FakeConductorReconnectTests
    {
        private static async Task WaitFor(Func<bool> condition, string what, int seconds = 30)
        {
            DateTime end = DateTime.UtcNow.AddSeconds(seconds);
            while (!condition())
            {
                Assert.True(DateTime.UtcNow < end, "Timed out waiting for: " + what);
                await Task.Delay(20);
            }
        }

        private static async Task<HoloNETClientAdmin> Admin(FakeConductor fake, int attempts, int intervalSeconds = 1)
        {
            var admin = new HoloNETClientAdmin(Dna(fake.Uri));
            admin.WebSocket.Config.ReconnectionAttempts = attempts;
            admin.WebSocket.Config.ReconnectionIntervalSeconds = intervalSeconds;
            admin.OnError += (s, e) => { };
            var connected = await admin.ConnectAsync(fake.Uri);
            Assert.True(connected.IsConnected, connected.Message);
            return admin;
        }

        private static async Task<HoloNETClientAppAgent> App(FakeConductor fake, int attempts)
        {
            var dna = Dna(fake.Uri);
            dna.HolochainConductorAppAgentURI = fake.Uri;
            dna.AppAuthenticationToken = new byte[] { 9, 9, 9 };
            var app = new HoloNETClientAppAgent("app", null, dna);
            app.HoloNETDNA.AgentPubKey = app.ConvertHoloHashToString(Agent());
            app.HoloNETDNA.DnaHash = app.ConvertHoloHashToString(Dna());
            app.WebSocket.Config.ReconnectionAttempts = attempts;
            app.WebSocket.Config.ReconnectionIntervalSeconds = 1;
            app.OnError += (s, e) => { };
            var connected = await app.ConnectAsync(fake.Uri);
            Assert.True(connected.IsConnected, connected.Message);
            return app;
        }

        [Fact]
        public async Task AdminConnectionDrops_ConnectsAgainAndCallsWork()
        {
            using var fake = new FakeConductor();
            using var admin = await Admin(fake, 5);
            int connectedAgain = 0;
            bool? reconnectingWhenTold = null;
            admin.OnConnected += (s, e) => Interlocked.Increment(ref connectedAgain);
            admin.OnDisconnected += (s, e) => reconnectingWhenTold ??= admin.IsReconnecting;

            await fake.DropClientsAsync();
            await WaitFor(() => connectedAgain == 1 && !admin.IsReconnecting, "the admin client to connect again");

            Assert.True(reconnectingWhenTold);
            Assert.Equal(WebSocketState.Open, admin.State);
            fake.Respond = (type, value) => FakeConductor.Ok("agent_pub_key_generated", Agent());
            var key = await admin.GenerateAgentPubKeyAsync();
            Assert.False(key.IsError, key.Message);

            await admin.DisconnectAsync();
            Assert.False(admin.IsReconnecting);
        }

        [Fact]
        public async Task AppConnectionDrops_SignsInAgain()
        {
            using var fake = new FakeConductor();
            using var app = await App(fake, 5);
            Assert.Single(fake.OtherMessages);
            int connectedAgain = 0;
            app.OnConnected += (s, e) => Interlocked.Increment(ref connectedAgain);

            await fake.DropClientsAsync();
            await WaitFor(() => connectedAgain == 1 && !app.IsReconnecting, "the app client to connect again");

            Assert.Equal(2, fake.OtherMessages.Count);
            Assert.Equal(fake.OtherMessages.First(), fake.OtherMessages.Last());
            await app.DisconnectAsync();
        }

        [Fact]
        public async Task DisconnectWhileWaiting_StopsReconnecting()
        {
            using var fake = new FakeConductor();
            using var admin = await Admin(fake, 5, 2);
            int connectedAgain = 0;
            admin.OnConnected += (s, e) => Interlocked.Increment(ref connectedAgain);

            await fake.DropClientsAsync();
            await WaitFor(() => admin.IsReconnecting, "reconnecting to start");
            var result = await admin.DisconnectAsync();

            Assert.True(result.IsDisconnected, result.Message);
            Assert.False(result.IsWarning);
            Assert.False(admin.IsReconnecting);
            await Task.Delay(3000);
            Assert.Equal(0, connectedAgain);
            Assert.NotEqual(WebSocketState.Open, admin.State);

            // Connecting again by hand still works, and that connection is looked after too.
            Assert.True((await admin.ConnectAsync(fake.Uri)).IsConnected);
            await fake.DropClientsAsync();
            await WaitFor(() => connectedAgain == 2 && !admin.IsReconnecting, "the new connection to be restored");
            await admin.DisconnectAsync();
        }

        [Fact]
        public async Task DisconnectOnPurpose_DoesNotReconnect()
        {
            using var fake = new FakeConductor();
            using var admin = await Admin(fake, 5);
            await admin.DisconnectAsync();
            Assert.False(admin.IsReconnecting);
            await Task.Delay(1500);
            Assert.NotEqual(WebSocketState.Open, admin.State);
        }

        [Fact]
        public async Task ZeroAttempts_TurnsReconnectingOff()
        {
            using var fake = new FakeConductor();
            using var admin = await Admin(fake, 0);
            bool disconnected = false;
            admin.OnDisconnected += (s, e) => disconnected = true;
            await fake.DropClientsAsync();
            await WaitFor(() => disconnected, "OnDisconnected");
            Assert.False(admin.IsReconnecting);
            await Task.Delay(1500);
            Assert.NotEqual(WebSocketState.Open, admin.State);
        }

        [Fact]
        public async Task RefusedToken_StopsAfterOneAttempt()
        {
            using var fake = new FakeConductor();
            using var app = await App(fake, 5);
            string error = null;
            app.OnError += (s, e) => { if (e.Reason != null && e.Reason.Contains("refused the sign-in token")) error = e.Reason; };
            fake.RejectAuthentication = true;

            await fake.DropClientsAsync();
            await WaitFor(() => error != null, "the refused token to be reported");

            Assert.False(app.IsReconnecting);
            Assert.Equal(2, fake.OtherMessages.Count);
            await Task.Delay(1500);
            Assert.Equal(2, fake.OtherMessages.Count);
        }

        [Fact]
        public async Task ConductorStaysAway_GivesUpWithAnError()
        {
            var fake = new FakeConductor();
            using var admin = await Admin(fake, 2);
            string error = null;
            admin.OnError += (s, e) => { if (e.Reason != null && e.Reason.Contains("could not connect again")) error = e.Reason; };

            await fake.DropClientsAsync();
            fake.Dispose();
            await WaitFor(() => error != null, "HoloNET to give up", 60);
            Assert.False(admin.IsReconnecting);
        }

        [Fact]
        public async Task FirstConnectionThatFails_IsNotRetried()
        {
            string uri;
            using (var fake = new FakeConductor())
                uri = fake.Uri;

            using var admin = new HoloNETClientAdmin(Dna(uri));
            admin.OnError += (s, e) => { };
            Assert.False((await admin.ConnectAsync(uri)).IsConnected);
            Assert.False(admin.IsReconnecting);
            Assert.False(admin.IsConnecting);
        }

        [Fact]
        public async Task Dispose_StopsReconnecting()
        {
            using var fake = new FakeConductor();
            var admin = await Admin(fake, 5, 5);
            await fake.DropClientsAsync();
            await WaitFor(() => admin.IsReconnecting, "reconnecting to start");
            admin.Dispose();
            Assert.False(admin.IsReconnecting);
        }
    }
}
