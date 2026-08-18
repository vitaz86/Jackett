using System.IO;
using Jackett.Common.Utils;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace Jackett.Test.Common.Utils
{
    [TestFixture]
    public class EnvironmentUtilTests
    {
        [Test]
        public void TestJackettVersion()
        {
            var version = EnvironmentUtil.JackettVersion();
            Assert.True(version.StartsWith("v"));
            Assert.AreEqual(3, version.Split('.').Length);
        }

        [Test]
        public void GetUpdateStagingRoot_uses_install_Updates_folder()
        {
            var installPath = Path.Combine(Path.GetTempPath(), "JackettInstall");
            var root = EnvironmentUtil.GetUpdateStagingRoot(installPath);
            Assert.AreEqual(Path.Combine(installPath, "Updates"), root);
        }

        [Test]
        public void GetUpdateStagingRoot_falls_back_to_os_temp_when_install_path_missing()
        {
            Assert.AreEqual(Path.GetTempPath(), EnvironmentUtil.GetUpdateStagingRoot(null));
            Assert.AreEqual(Path.GetTempPath(), EnvironmentUtil.GetUpdateStagingRoot(""));
            Assert.AreEqual(Path.GetTempPath(), EnvironmentUtil.GetUpdateStagingRoot("   "));
        }
    }
}
