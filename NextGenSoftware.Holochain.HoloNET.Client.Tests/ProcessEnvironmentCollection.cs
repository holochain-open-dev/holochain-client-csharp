using Xunit;

namespace NextGenSoftware.Holochain.HoloNET.Client.Tests
{
    /// <summary>Tests that change environment variables, which the whole process shares, so they run one at a time.</summary>
    [CollectionDefinition(ProcessEnvironment.Collection, DisableParallelization = true)]
    public class ProcessEnvironment
    {
        public const string Collection = "Process environment";
    }
}
