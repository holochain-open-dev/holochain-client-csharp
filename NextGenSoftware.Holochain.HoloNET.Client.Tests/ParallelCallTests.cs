using System.Linq;
using System.Threading.Tasks;
using MessagePack;
using Xunit;

namespace NextGenSoftware.Holochain.HoloNET.Client.Tests
{
    /// <summary>Many threads using one client at once, as a game or a web server does.</summary>
    public class ParallelCallTests
    {
        [Fact]
        public async Task ZomeCallsFromManyThreadsOnOneClientAllGetTheirOwnAnswer()
        {
            var (fake, app) = await FakeConductorZomeCallTests.Ready();
            using (fake)
            {
                fake.Respond = (t, v) => FakeConductor.Ok("zome_called", MessagePackSerializer.Serialize(true));
                for (int round = 0; round < 5; round++)
                {
                    string[] names = Enumerable.Range(0, 16 * 50).Select(i => "fn" + i).ToArray();
                    var answers = await Task.WhenAll(Enumerable.Range(0, 16).Select(thread => Task.Run(async () =>
                        await Task.WhenAll(names.Skip(thread * 50).Take(50).Select(name => app.CallZomeFunctionAsync("oasis", name, new { x = 1 }))))));
                    var all = answers.SelectMany(a => a).ToArray();
                    Assert.All(all, a => Assert.False(a.IsError, a.Message));
                    Assert.Equal(names, all.Select(a => a.ZomeFunction));
                }
                await app.DisconnectAsync();
            }
        }

        [Fact]
        public async Task AdminCallsFromManyThreadsOnOneClientAllGetAnAnswer()
        {
            var (fake, admin) = await FakeConductorAdminTests.ConnectAdmin();
            using (fake)
            {
                fake.Respond = (t, v) => FakeConductor.Ok("agent_pub_key_generated", FakeConductorAdminTests.Agent());
                for (int round = 0; round < 5; round++)
                {
                    var answers = await Task.WhenAll(Enumerable.Range(0, 16).Select(_ => Task.Run(async () =>
                        await Task.WhenAll(Enumerable.Range(0, 50).Select(__ => admin.GenerateAgentPubKeyAsync())))));
                    Assert.All(answers.SelectMany(a => a), a => Assert.False(a.IsError, a.Message));
                }
                await admin.DisconnectAsync();
            }
        }
    }
}
