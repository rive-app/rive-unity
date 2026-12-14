using System;
using System.Collections;
using System.Text;
using NUnit.Framework;
using Rive.Tests.Utils;
using Rive.Utils;
using UnityEngine.TestTools;

namespace Rive.Tests
{
    /// Index lookups on files that use a name twice. The test files are
    /// patched as they load so two items share a name.
    public class DuplicateNameTests
    {
        private TestAssetLoadingManager m_loader;
        private MockLogger m_logger;
        private IDebugLogger m_previousLogger;

        [SetUp]
        public void SetUp()
        {
            m_loader = new TestAssetLoadingManager();
            m_previousLogger = DebugLogger.Instance;
            m_logger = new MockLogger();
            DebugLogger.Instance = m_logger;
        }

        [TearDown]
        public void TearDown()
        {
            DebugLogger.Instance = m_previousLogger;
            m_loader.UnloadAllAssets();
        }

        [UnityTest]
        public IEnumerator ViewModel_CreateInstanceAt_GivesEachInstanceWithTheSameName()
        {
            byte[] bytes = null;
            yield return LoadBytes(TestAssetReferences.riv_asset_databinding_test, b => bytes = b);
            // Instance names follow property key 4. The first match is
            // Jane's name, the second is her name property's value.
            bytes = RenameFirst(bytes, "Jane", "Steve");

            using (File file = File.Load(bytes, (File.CustomAssetLoaderCallback)null))
            {
                ViewModel person = file.GetViewModelByName("PersonViewModel");
                CollectionAssert.AreEqual(new[] { "Steve", "Steve" }, person.InstanceNames);

                using (ViewModelInstance first = person.CreateInstanceAt(0))
                using (ViewModelInstance second = person.CreateInstanceAt(1))
                {
                    Assert.AreEqual("Steve", first.GetStringProperty("name").Value);
                    Assert.AreEqual("Jane", second.GetStringProperty("name").Value,
                        "Index 1 should be the second instance, not the first one with its name.");
                }
            }
        }

        [UnityTest]
        public IEnumerator File_Artboard_WarnsWhenItsNameIsUsedEarlier()
        {
            byte[] bytes = null;
            yield return LoadBytes(TestAssetReferences.riv_artboard_db_test, b => bytes = b);
            bytes = RenameFirst(bytes, "ArtboardGreen", "ArtboardBlue");

            using (File file = File.Load(bytes, (File.CustomAssetLoaderCallback)null))
            {
                int first = -1;
                int second = -1;
                for (uint i = 0; i < file.ArtboardCount; i++)
                {
                    if (file.ArtboardName(i) != "ArtboardBlue")
                    {
                        continue;
                    }
                    if (first < 0)
                    {
                        first = (int)i;
                    }
                    else
                    {
                        second = (int)i;
                    }
                }
                Assert.GreaterOrEqual(second, 0, "The patch should leave two artboards named ArtboardBlue.");

                using (Artboard expected = file.Artboard((uint)first))
                using (Artboard artboard = file.Artboard((uint)second))
                {
                    Assert.IsNotNull(artboard);
                    Assert.IsTrue(m_logger.LoggedWarningsContains("both named \"ArtboardBlue\""),
                        "Asking for the second one should say it gives the first.");
                    // Its info should describe the instance it really is.
                    Assert.AreEqual(expected.Width, artboard.Width);
                    Assert.AreEqual(expected.Height, artboard.Height);
                    Assert.AreEqual(expected.StateMachineCount, artboard.StateMachineCount);
                }
            }
        }

        private IEnumerator LoadBytes(string path, Action<byte[]> loaded)
        {
            Asset asset = null;
            yield return m_loader.LoadAssetCoroutine<Asset>(
                path,
                a => asset = a,
                () => Assert.Fail($"Failed to load {path}."));
            loaded((byte[])asset.Bytes.Clone());
        }

        /// Swaps the first name property (key 4, then its length) that holds
        /// from. Nothing in a .riv points at byte offsets, so the length can
        /// change.
        private static byte[] RenameFirst(byte[] bytes, string from, string to)
        {
            byte[] find = Prefixed(from);
            byte[] replace = Prefixed(to);
            for (int i = 0; i + find.Length <= bytes.Length; i++)
            {
                int j = 0;
                while (j < find.Length && bytes[i + j] == find[j])
                {
                    j++;
                }
                if (j < find.Length)
                {
                    continue;
                }
                var patched = new byte[bytes.Length - find.Length + replace.Length];
                Buffer.BlockCopy(bytes, 0, patched, 0, i);
                Buffer.BlockCopy(replace, 0, patched, i, replace.Length);
                Buffer.BlockCopy(bytes, i + find.Length, patched, i + replace.Length, bytes.Length - i - find.Length);
                return patched;
            }
            Assert.Fail($"No name \"{from}\" in the test file.");
            return bytes;
        }

        private static byte[] Prefixed(string name)
        {
            byte[] text = Encoding.UTF8.GetBytes(name);
            var result = new byte[text.Length + 2];
            result[0] = 4;
            result[1] = (byte)text.Length;
            Buffer.BlockCopy(text, 0, result, 2, text.Length);
            return result;
        }
    }
}
