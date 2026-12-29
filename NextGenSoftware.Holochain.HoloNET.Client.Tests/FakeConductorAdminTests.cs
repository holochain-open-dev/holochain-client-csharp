using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace NextGenSoftware.Holochain.HoloNET.Client.Tests
{
    /// <summary>Admin API against <see cref="FakeConductor"/>: every request's success decode and error path.</summary>
    public class FakeConductorAdminTests
    {
        internal static byte[] Hash(byte prefix2, byte fill = 7)
        {
            var h = Enumerable.Repeat(fill, 39).ToArray();
            h[0] = 0x84; h[1] = prefix2; h[2] = 0x24;
            return h;
        }

        internal static byte[] Agent(byte fill = 1) => Hash(0x20, fill);
        internal static byte[] Dna(byte fill = 2) => Hash(0x2d, fill);
        internal static byte[] Action(byte fill = 3) => Hash(0x29, fill);

        internal static HoloNETDNA Dna(string uri) => new HoloNETDNA
        {
            AutoStartHolochainConductor = false,
            AutoShutdownHolochainConductor = false,
            HolochainConductorAdminURI = uri,
            LogToFile = false,
            LogToConsole = false
        };

        internal static async Task<(FakeConductor, HoloNETClientAdmin)> ConnectAdmin()
        {
            var fake = new FakeConductor();
            var admin = new HoloNETClientAdmin(Dna(fake.Uri));
            admin.WebSocket.Config.ReconnectionAttempts = 0; // FakeConductorReconnectTests covers reconnecting.
            var connected = await admin.ConnectAsync(fake.Uri);
            Assert.True(connected.IsConnected, connected.Message);
            return (fake, admin);
        }

        [Fact]
        public async Task ConnectingAgainToAnotherConductor_UsesTheNewAddress()
        {
            var (first, admin) = await ConnectAdmin();
            using (first)
            using (var second = new FakeConductor())
            {
                await admin.DisconnectAsync();
                var connected = await admin.ConnectAsync(second.Uri);
                Assert.True(connected.IsConnected, connected.Message);
                second.Respond = (type, value) => FakeConductor.Ok("agent_pub_key_generated", Agent());
                var key = await admin.GenerateAgentPubKeyAsync();
                Assert.False(key.IsError, key.Message);
                Assert.Single(second.Requests);
                Assert.Empty(first.Requests);
                await admin.DisconnectAsync();
            }
        }

        [Fact]
        public async Task Disconnecting_WhenTheConductorCutsTheConnection_StillDisconnects()
        {
            var (fake, admin) = await ConnectAdmin();
            using (fake)
            {
                fake.CutConnectionOnClose = true;
                var result = await admin.DisconnectAsync().WaitAsync(TimeSpan.FromSeconds(20));
                Assert.True(result.IsDisconnected, result.Message);
                Assert.False(admin.IsDisconnecting);
                fake.CutConnectionOnClose = false;
                Assert.True((await admin.ConnectAsync(fake.Uri)).IsConnected);
                await admin.DisconnectAsync();
            }
        }

        [Fact]
        public async Task ConnectingAgainWithoutAnAddress_UsesTheLastOne_UntilTheSettingsChange()
        {
            using (var first = new FakeConductor())
            using (var second = new FakeConductor())
            {
                var dna = new HoloNETDNA { AutoStartHolochainConductor = false, HolochainConductorAdminURI = "ws://127.0.0.1:1", HolochainConductorAppAgentURI = "ws://127.0.0.1:1" };
                var admin = new HoloNETClientAdmin(dna);
                Assert.True((await admin.ConnectAsync(first.Uri)).IsConnected);
                await admin.DisconnectAsync();

                var again = await admin.ConnectAsync();
                Assert.True(again.IsConnected, again.Message);
                first.Respond = (type, value) => FakeConductor.Ok("agent_pub_key_generated", Agent());
                Assert.False((await admin.GenerateAgentPubKeyAsync()).IsError);
                Assert.Single(first.Requests);
                Assert.Equal(0, second.Requests.Count);
                await admin.DisconnectAsync();

                admin.HoloNETDNA.HolochainConductorAdminURI = second.Uri;
                var changed = await admin.ConnectAsync();
                Assert.True(changed.IsConnected, changed.Message);
                second.Respond = (type, value) => FakeConductor.Ok("agent_pub_key_generated", Agent());
                Assert.False((await admin.GenerateAgentPubKeyAsync()).IsError);
                Assert.Single(first.Requests);
                Assert.Equal(1, second.Requests.Count);
                await admin.DisconnectAsync();
            }
        }

        [Fact]
        public async Task GenerateAgentPubKey_DecodesTheKey_AndReportsConductorErrors()
        {
            var (fake, admin) = await ConnectAdmin();
            using (fake)
            {
                fake.Respond = (type, value) => { Assert.Equal("generate_agent_pub_key", type); return FakeConductor.Ok("agent_pub_key_generated", Agent()); };
                var ok = await admin.GenerateAgentPubKeyAsync();
                Assert.False(ok.IsError, ok.Message);
                Assert.False(string.IsNullOrEmpty(ok.AgentPubKey));

                fake.Respond = (type, value) => FakeConductor.Error();
                var failed = await admin.GenerateAgentPubKeyAsync();
                Assert.True(failed.IsError);
                Assert.Contains("fake conductor error", failed.Message);
                await admin.DisconnectAsync();
            }
        }
    }
}
