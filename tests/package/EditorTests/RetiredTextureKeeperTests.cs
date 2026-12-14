#if RIVE_USING_EXPERIMENTAL
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rive.Tests
{
    /// <summary>
    /// The keeper frees textures in edit mode and after a domain reload.
    /// </summary>
    public class RetiredTextureKeeperTests
    {
        private const int FrameBudget = 300;
        // Locals come back empty after a reload, so the reload test keeps
        // what it needs here.
        private const string ReloadedKey = "Rive.Tests.RetiredTextureKeeper.Reloaded";
        private const string TextureKey = "Rive.Tests.RetiredTextureKeeper.Texture";
        private const string BaselineKey = "Rive.Tests.RetiredTextureKeeper.Baseline";

        [TearDown]
        public void TearDown()
        {
            RetiredTextureKeeper.PausedForTests = false;
            EditorPrefs.DeleteKey(ReloadedKey);
            EditorPrefs.DeleteKey(TextureKey);
            EditorPrefs.DeleteKey(BaselineKey);
        }

        // Native never wrapped it, so its ticket is done straight away.
        private static int RetireUnwrappedTexture()
        {
            var texture = new RenderTexture(4, 4, 0);
            texture.Create();
            // Starts the queue so the retire reaches native.
            Assert.IsNotNull(RenderImageCommandQueue.Instance);
            RenderImageCommandQueue.RetireTexture(texture.GetNativeTexturePtr(), texture);
            RenderImageCommandQueue.Shutdown();
            Assert.IsTrue(texture != null, "Freed before native ended its ticket.");
            return texture.GetInstanceID();
        }

        private static RenderTexture Find(int id)
        {
            return EditorUtility.InstanceIDToObject(id) as RenderTexture;
        }

        [UnityTest]
        public IEnumerator KeptTexture_IsFreedInEditMode()
        {
            int baseline = RetiredTextureKeeper.CountForTests;
            int id = RetireUnwrappedTexture();
            Assert.AreEqual(baseline + 1, RetiredTextureKeeper.CountForTests);

            for (int i = 0; i < FrameBudget && Find(id) != null; i++)
            {
                yield return null;
            }

            Assert.IsTrue(Find(id) == null, "Never freed.");
            Assert.AreEqual(baseline, RetiredTextureKeeper.CountForTests);
        }

        // Paused until the reload, so only the reloaded keeper can free it.
        // The cases run back to back to check nothing piles up.
        [UnityTest]
        [Explicit("Reloads the domain, which Burst sometimes crashes the editor on.")]
        public IEnumerator KeptTexture_IsFreedAfterADomainReload([Values(1, 2, 3)] int run)
        {
            if (!RetiredTextureKeeper.PausedForTests && !EditorPrefs.GetBool(ReloadedKey))
            {
                EditorPrefs.SetInt(BaselineKey, RetiredTextureKeeper.CountForTests);
                RetiredTextureKeeper.PausedForTests = true;
                EditorPrefs.SetInt(TextureKey, RetireUnwrappedTexture());
                EditorPrefs.SetBool(ReloadedKey, true);
                EditorUtility.RequestScriptReload();
                yield return new WaitForDomainReload();
            }
            Assert.IsTrue(EditorPrefs.GetBool(ReloadedKey), "The domain didn't reload.");
            Assert.IsFalse(RetiredTextureKeeper.PausedForTests, "The domain didn't reload.");
            int id = EditorPrefs.GetInt(TextureKey);

            for (int i = 0; i < FrameBudget && Find(id) != null; i++)
            {
                yield return null;
            }

            Assert.IsTrue(Find(id) == null, $"Never freed after reload {run}.");
            Assert.AreEqual(EditorPrefs.GetInt(BaselineKey), RetiredTextureKeeper.CountForTests);
        }
    }
}
#endif
