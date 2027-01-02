using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static NextGenSoftware.Holochain.HoloNET.Client.Tests.FakeConductorAdminTests;

namespace NextGenSoftware.Holochain.HoloNET.Client.Tests
{
    /// <summary>
    /// Requests from many threads at once. The request tables were plain Dictionaries, so under load a reply was sometimes taken for
    /// another request's ("unexpected 'ok' response"), threw "The given key was not present", or never reached its caller.
    /// </summary>
    public class ConcurrentRequestsTests
    {
        [Fact]
        public async Task EveryCallerGetsItsOwnReply()
        {
            using var fake = new FakeConductor();
            var app = await FakeConductorAppErrorTests.ConnectApp(fake);
            fake.Respond = (type, value) => type == "list_wasm_host_functions" ? FakeConductor.Ok("list_wasm_host_functions", new[] { "f" }) : FakeConductor.Ok("ok", null);

            Task<string>[] callers = Enumerable.Range(0, 16).Select(n => Task.Run(async () =>
            {
                for (int i = 0; i < 300; i++)
                {
                    HoloNETDataReceivedBaseEventArgs r = n % 2 == 0
                        ? await app.SendDirectSignalAsync(Dna(), new[] { Agent() }, new byte[] { 1 })
                        : await app.ListWasmHostFunctionsAsync();
                    if (r == null || r.IsError)
                        return $"caller {n}, request {i}: {r?.Message ?? "null"}";
                }
                return null;
            })).ToArray();

            string[] problems = (await Task.WhenAll(callers).WaitAsync(TimeSpan.FromSeconds(60))).Where(p => p != null).ToArray();
            Assert.True(problems.Length == 0, string.Join("; ", problems));
            await app.DisconnectAsync();
        }
    }
}
