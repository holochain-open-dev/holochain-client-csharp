using NextGenSoftware.Holochain.HoloNET.Client;
using NextGenSoftware.Holochain.HoloNET.Client.Interfaces;
using Xunit;

namespace NextGenSoftware.Holochain.HoloNET.Client.Tests
{
    public class InstallDefaultsTests
    {
        [Theory]
        [InlineData(typeof(HoloNETClientAdmin))]
        [InlineData(typeof(IHoloNETClientAdmin))]
        public void Installing_an_app_keeps_an_already_installed_one_unless_asked(Type type)
        {
            var flags = type.GetMethods()
                .SelectMany(method => method.GetParameters())
                .Where(parameter => parameter.Name == "uninstallhAppIfAlreadyInstalled")
                .ToList();

            Assert.NotEmpty(flags);
            Assert.All(flags, flag => Assert.Equal(false, flag.DefaultValue));
        }
    }
}
