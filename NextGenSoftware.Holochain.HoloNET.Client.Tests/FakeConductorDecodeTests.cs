using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;
using Xunit;
using Xunit.Abstractions;
using static NextGenSoftware.Holochain.HoloNET.Client.Tests.FakeConductorAdminTests;

namespace NextGenSoftware.Holochain.HoloNET.Client.Tests
{
    /// <summary>These tests count exceptions, memory and log lines for the whole process, so nothing else may run beside them.</summary>
    [CollectionDefinition(Name, DisableParallelization = true)]
    public class DecodeCostCollection
    {
        public const string Name = "Decode cost";
    }

    /// <summary>What a reply costs to decode, and what happens to a reply that is empty or unknown.</summary>
    [Collection(DecodeCostCollection.Name)]
    public class FakeConductorDecodeTests
    {
        private readonly ITestOutputHelper _output;

        public FakeConductorDecodeTests(ITestOutputHelper output) => _output = output;

        private static object[] Records(int count) =>
            Enumerable.Range(0, count).Select(i => (object)FakeConductorZomeCallTests.Record(FakeConductorZomeCallTests.EntryFields(), (byte)i)).ToArray();

        private static void Reply(FakeConductor fake, object returnValue)
        {
            byte[] bytes = MessagePackSerializer.Serialize(returnValue);
            fake.Respond = (type, value) => FakeConductor.Ok("zome_called", bytes);
        }

        private static async Task<HoloNETDataReceivedEventArgs> ReceiveUnsolicited(Dictionary<string, object> frame, List<string> errors)
        {
            using var fake = new FakeConductor();
            var dna = Dna(fake.Uri);
            dna.HolochainConductorAppAgentURI = fake.Uri;
            dna.AppAuthenticationToken = new byte[] { 9, 9, 9 };
            dna.EnforceRequestToResponseIdMatchingBehaviour = EnforceRequestToResponseIdMatchingBehaviour.Ignore;
            var app = new HoloNETClientAppAgent("app", null, dna);
            app.WebSocket.Config.ReconnectionAttempts = 0;
            Assert.True((await app.ConnectAsync(fake.Uri)).IsConnected);

            int zomeResults = 0;
            var received = new TaskCompletionSource<HoloNETDataReceivedEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);
            app.OnZomeFunctionCallBack += (s, e) => Interlocked.Increment(ref zomeResults);
            app.OnError += (s, e) => { lock (errors) errors.Add(e.Reason); };
            app.OnDataReceived += (s, e) => received.TrySetResult(e);

            await fake.SendRawAsync(MessagePackSerializer.Serialize(frame));
            Assert.True(await Task.WhenAny(received.Task, Task.Delay(5000)) == received.Task, "the reply was not surfaced");
            await Task.Delay(200);
            Assert.Equal(0, zomeResults);
            await app.DisconnectAsync();
            return received.Task.Result;
        }

        [Fact]
        public async Task ReplyWithNoData_IsAnError_NotAZomeResult()
        {
            var errors = new List<string>();
            var e = await ReceiveUnsolicited(new Dictionary<string, object> { ["id"] = 999999UL, ["type"] = "response", ["data"] = null }, errors);
            Assert.True(e.IsError);
            Assert.Contains("had no data", e.Message);
            lock (errors) Assert.Contains(errors, reason => reason.Contains("had no data"));
        }

        [Fact]
        public async Task ReplyOfAnUnknownType_IsAnError_NotAZomeResult()
        {
            var errors = new List<string>();
            var e = await ReceiveUnsolicited(new Dictionary<string, object>
            {
                ["id"] = 999999UL, ["type"] = "response",
                ["data"] = MessagePackSerializer.Serialize(FakeConductor.Ok("from_the_future", 1))
            }, errors);
            Assert.True(e.IsError);
            Assert.Contains("from_the_future", e.Message);
            lock (errors) Assert.Contains(errors, reason => reason.Contains("from_the_future"));
        }

        [Fact]
        public async Task ListReply_ReturnsEveryRecord_WithoutThrowingInside()
        {
            var (fake, app) = await FakeConductorZomeCallTests.Ready();
            using (fake)
            {
                Reply(fake, Records(3));
                var thrown = new List<Exception>();
                EventHandler<FirstChanceExceptionEventArgs> count = (s, e) =>
                {
                    if (e.Exception is MessagePackSerializationException || e.Exception is InvalidCastException)
                        lock (thrown) thrown.Add(e.Exception);
                };
                AppDomain.CurrentDomain.FirstChanceException += count;
                ZomeFunctionCallBackEventArgs result;
                try { result = await app.CallZomeFunctionAsync("oasis", "fn", new { x = 1 }, typeof(TestEntry)); }
                finally { AppDomain.CurrentDomain.FirstChanceException -= count; }

                Assert.False(result.IsError, result.Message);
                Assert.Equal(3, result.Records.Count);
                Assert.All(result.Records, record => Assert.Equal("Ada", Assert.IsType<TestEntry>(record.EntryDataObject).Name));
                Assert.Equal(3, result.KeyValuePairAsString.Split('\n').Count(line => line == "name=Ada"));
                lock (thrown) Assert.Empty(thrown);
                await app.DisconnectAsync();
            }
        }

        [Fact]
        public async Task DecodingAList_TakesMemoryInLineWithItsSize()
        {
            var (fake, app) = await FakeConductorZomeCallTests.Ready();
            using (fake)
            {
                async Task<long> Measure(int records)
                {
                    Reply(fake, Records(records));
                    long before = GC.GetTotalAllocatedBytes(true);
                    var result = await app.CallZomeFunctionAsync("oasis", "fn", new { x = records }, typeof(TestEntry));
                    long used = GC.GetTotalAllocatedBytes(true) - before;
                    Assert.Equal(records, result.Records.Count);
                    return used;
                }

                await Measure(100); // warm up
                long hundred = await Measure(100);
                long fourHundred = await Measure(400);
                _output.WriteLine($"Memory per record: {hundred / 100:N0} bytes in a list of 100, {fourHundred / 400:N0} in a list of 400.");
                Assert.True(fourHundred < hundred * 6, $"100 records took {hundred:N0} bytes and 400 took {fourHundred:N0}.");
                await app.DisconnectAsync();
            }
        }

        [Fact]
        public async Task TenThousandSignals_AreAllDelivered()
        {
            const int signals = 10000;
            using var fake = new FakeConductor();
            var app = await FakeConductorAppErrorTests.ConnectApp(fake);
            int received = 0, wrong = 0;
            var all = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            app.OnSignalCallBack += (s, e) =>
            {
                if (e.IsError || e.SignalData == null || !e.SignalData.ContainsKey("n"))
                    Interlocked.Increment(ref wrong);
                if (Interlocked.Increment(ref received) == signals)
                    all.TrySetResult(true);
            };

            var signal = FakeConductor.Ok("app", new Dictionary<string, object>
            {
                ["cell_id"] = new object[] { Dna(), Agent() },
                ["zome_name"] = "oasis",
                ["signal"] = MessagePackSerializer.Serialize(new Dictionary<string, object> { ["n"] = 1 })
            });
            for (int i = 0; i < signals; i++)
                await fake.SendSignalAsync(signal);

            await Task.WhenAny(all.Task, Task.Delay(60000));
            Assert.Equal(signals, received);
            Assert.Equal(0, wrong);
            await app.DisconnectAsync();
        }

        [Fact]
        public async Task ReceivingSignals_TakesMemoryInLineWithTheirNumber()
        {
            using var fake = new FakeConductor();
            var app = await FakeConductorAppErrorTests.ConnectApp(fake);
            int left = 0;
            TaskCompletionSource<bool> all = null;
            app.OnSignalCallBack += (s, e) =>
            {
                if (Interlocked.Decrement(ref left) == 0)
                    all.TrySetResult(true);
            };
            var signal = FakeConductor.Ok("app", new Dictionary<string, object>
            {
                ["cell_id"] = new object[] { Dna(), Agent() },
                ["zome_name"] = "oasis",
                ["signal"] = MessagePackSerializer.Serialize(new Dictionary<string, object> { ["n"] = 1 })
            });

            async Task<long> Measure(int signals)
            {
                all = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                Volatile.Write(ref left, signals);
                long before = GC.GetTotalAllocatedBytes(true);
                for (int i = 0; i < signals; i++)
                    await fake.SendSignalAsync(signal);
                Assert.True(await Task.WhenAny(all.Task, Task.Delay(60000)) == all.Task, $"{Volatile.Read(ref left)} of {signals} signals did not arrive.");
                return GC.GetTotalAllocatedBytes(true) - before;
            }

            await Measure(1000); // warm up
            long oneThousand = await Measure(1000);
            long tenThousand = await Measure(10000);
            _output.WriteLine($"Memory per signal: {oneThousand / 1000:N0} bytes over 1,000 signals, {tenThousand / 10000:N0} over 10,000.");
            Assert.True(tenThousand < oneThousand * 15, $"1,000 signals took {oneThousand:N0} bytes and 10,000 took {tenThousand:N0}.");
            await app.DisconnectAsync();
        }

        [Fact]
        public void SignalText_IsMadeWhenRead_AndCanBeSet()
        {
            SignalCallBackEventArgs With(byte[] data) => new SignalCallBackEventArgs { RawSignalData = new SignalData { Data = data } };

            Assert.Null(new SignalCallBackEventArgs().SignalDataAsString);
            Assert.Equal("", With(null).SignalDataAsString);
            Assert.Equal("", With(new byte[0]).SignalDataAsString);
            Assert.Equal("{\"message\":\"hi\"}", With(MessagePackSerializer.Serialize(new Dictionary<string, object> { ["message"] = "hi" })).SignalDataAsString);
            byte[] opaque = { 0xc1, 0xff, 0x00 }; // 0xc1 is never used in MessagePack
            Assert.Equal(Convert.ToBase64String(opaque), With(opaque).SignalDataAsString);

            var set = With(opaque);
            set.SignalDataAsString = "mine";
            Assert.Equal("mine", set.SignalDataAsString);
        }

        [Fact]
        public void RecordText_IsMadeWhenRead_AndCanBeSet()
        {
            Assert.Null(new Record().BytesString);
            Assert.Equal("1,2,3", new Record { Bytes = new byte[] { 1, 2, 3 } }.BytesString);
            Assert.Equal("mine", new Record { Bytes = new byte[] { 1 }, BytesString = "mine" }.BytesString);
        }
    }
}
