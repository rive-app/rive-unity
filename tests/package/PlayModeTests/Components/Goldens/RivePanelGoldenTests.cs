#if RIVE_USING_GRAPHICS_TEST_FRAMEWORK

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Rive.Tests.Utils;
using System;
using System.Linq;
using Rive.Components;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.TestTools.Graphics;
using Rive.Utils;

namespace Rive.Tests
{
    public class TestPrefabReferences
    {

        public const string RivePanelWithSingleWidget = "Packages/app.rive.rive-unity.tests/PlayModeTests/Components/Goldens/TestPanels/RivePanelWithSingleWidget.prefab";
        public const string RivePanelWithMultipleWidgets = "Packages/app.rive.rive-unity.tests/PlayModeTests/Components/Goldens/TestPanels/RivePanelWithMultipleWidgets.prefab";
        public const string RivePanelWithSingleWidgetAndLayout = "Packages/app.rive.rive-unity.tests/PlayModeTests/Components/Goldens/TestPanels/RivePanelWithSingleWidgetAndLayout.prefab";
        public const string RivePanelWithProceduralWidget = "Packages/app.rive.rive-unity.tests/PlayModeTests/Components/Goldens/TestPanels/RivePanelWithProceduralWidget.prefab";

        public const string RivePanelWithEmptySingleWidget = "Packages/app.rive.rive-unity.tests/PlayModeTests/Components/Goldens/TestPanels/RivePanelWithEmptySingleWidget.prefab";

        public const string RivePanelWithInitialFrameInputs = "Packages/app.rive.rive-unity.tests/PlayModeTests/Components/Goldens/TestPanels/RivePanelWithInitialFrameInputs.prefab";
    }

    public class RivePanelGoldenTests
    {
        private class CustomTestCases
        {
            public const string AtlasStrategy_Renders_MultiplePanels = "AtlasStrategy_Renders_MultiplePanels";
        }

        public class PanelScenario
        {
            public string GoldenId { get; }
            public string PanelPrefabPath { get; }
            public Action<RivePanel> ConfigurePanel { get; }
            public IEnumerator WaitCondition { get; }

            public bool IncludeInTransformChangeTests { get; set; } = false;

            public PanelScenario(
                string goldenId,
                string panelPrefabPath,
                Action<RivePanel> configurePanel = null,
                IEnumerator waitCondition = null,
                bool includeInTransformChangeTests = false)
            {
                GoldenId = goldenId;
                PanelPrefabPath = panelPrefabPath;
                ConfigurePanel = configurePanel ?? (_ => { });
                WaitCondition = waitCondition;
                IncludeInTransformChangeTests = includeInTransformChangeTests;
            }

            public static IEnumerator WaitForSeconds(float seconds)
            {
                yield return new UnityEngine.WaitForSeconds(seconds);
            }

            public static IEnumerator WaitAFrame()
            {
                yield return null;
            }
        }

        private GoldenTestHelper m_goldenHelper;
        private TestAssetLoadingManager m_testAssetLoadingManager;

        private Camera m_camera;

        private PanelScenario[] GetTestCases()
        {
            return new[]
        {
            new PanelScenario(
                goldenId: "RivePanelWithMultipleWidgets",
                panelPrefabPath: TestPrefabReferences.RivePanelWithMultipleWidgets,
                includeInTransformChangeTests: true
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Contain;
                },
                includeInTransformChangeTests: true

            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Fill",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Fill;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Cover",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Cover;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_FitWidth",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.FitWidth;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_FitHeight",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.FitHeight;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_None",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.None;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_ScaleDown",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                }
            ),

            // Alignment
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_TopLeft",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.TopLeft;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_TopCenter",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.TopCenter;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_TopRight",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.TopRight;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_CenterLeft",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.CenterLeft;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_CenterCenter",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.Center;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_CenterRight",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.CenterRight;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_BottomLeft",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.BottomLeft;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_BottomCenter",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.BottomCenter;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidget_Artboard_FitMode_Contain_Alignment_BottomRight",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: (panel) => {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.ScaleDown;
                    widget.Alignment = Alignment.BottomRight;
                }
            ),



            // Layout scaling modes

            //ReferenceArtboardSize
            // The widget will look the same at different resolutions, as long as the aspect ratio is the same.
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ReferenceArtboardSize_Landscape_1920x1080",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1920, 1080));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ReferenceArtboardSize;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ReferenceArtboardSize_Portrait_1080x1920",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1080, 1920));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ReferenceArtboardSize;
                }
            ),
             new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ReferenceArtboardSize_Landscape_1280x720",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1280, 720));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ReferenceArtboardSize;
                }
            ),

            // ConstantPixelSize 
            // The widget will look smaller on a larger resolution screen, and larger on a smaller resolution screen.
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ReferenceArtboardSize_Landscape_1920x1080_ScaleFactor_2",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1920, 1080));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ReferenceArtboardSize;
                    widget.ScaleFactor = 2f;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ConstantPixelSize_Landscape_1920x1080",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1920, 1080));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ConstantPixelSize;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ConstantPixelSize_Portrait_1080x1920",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1080, 1920));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ConstantPixelSize;
                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ConstantPixelSize_Landscape_1280x720",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1280, 720));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ConstantPixelSize;
                }
            ),            
            // Test that the layout is affected by dpi:
            // For example, higher DPR device it appear zoomed in, while lower DPR device it appear zoomed out.
             new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ConstantPhysicalSize_Landscape_1920x1080_HighDPI",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1920, 1080));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.UseFallbackDPI = true;
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ConstantPhysicalSize;
                    widget.FallbackDPI = 225f;
                    widget.ReferenceDPI = 150f;


                }
            ),
            new PanelScenario(
                goldenId: "RivePanelWithSingleWidgetAndLayout_FitMode_Layout_ConstantPhysicalSize_Landscape__1920x1080_LowDPI",
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                configurePanel: (panel) => {
                    panel.SetDimensions(new Vector2(1920, 1080));
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.UseFallbackDPI = true;
                    widget.Fit = Fit.Layout;
                    widget.ScalingMode = LayoutScalingMode.ConstantPhysicalSize;
                    widget.FallbackDPI = 96f;
                    widget.ReferenceDPI = 150f;


                }
            ),
        };
        }

        private static IEnumerator WaitForPanelRenderSettled(RivePanel panel, int frames = 1)
        {
            // We use WaitForEndOfFrame to ensure the render pass has executed.
            // Some flows (e.g. layout/RectTransform changes) might defer redraw to the next Tick/frame.
            for (int i = 0; i < frames; i++)
            {
                yield return null;
                yield return new WaitForEndOfFrame();
            }
        }

        // The data binding goldens run in both threading modes against the same
        // reference image. A BackgroundThread panel gives handles and draws a frame
        // later, so these helpers wait for that; MainThread keeps its old waits.

        /// The first frame that shows the widgets. A BackgroundThread panel draws once
        /// the load has landed and its first advance has, so this waits for the
        /// first frame the texture has anything in. A frame of defaults before
        /// the values set on load would then fail the golden.
        private static IEnumerator WaitForFirstFrame(RivePanel panel, params RiveWidget[] widgets)
        {
            foreach (RiveWidget widget in widgets)
            {
                yield return RivePanelTestUtils.WaitForLoaded(widget);
            }
            if (panel.ThreadingMode == ThreadingMode.MainThread)
            {
                yield return new WaitForEndOfFrame();
                yield break;
            }
            // The panel starts empty, so the first frame with content is its first draw.
            yield return new WaitForEndOfFrame();
            float deadline = Time.realtimeSinceStartup + 10f;
            while (!HasContent(panel.RenderTexture))
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, "The panel didn't draw within 10 seconds.");
                yield return null;
                yield return new WaitForEndOfFrame();
            }
        }

        /// After a change. Either kind of panel records on the server
        /// asynchronously, so a fixed frame count only works if the server wins
        /// the race with the render thread. A busy server or graphics jobs often
        /// lose it, so this waits for the records, after which the next render
        /// event shows them. A BackgroundThread panel also sends the change with
        /// its next tick, so it waits for that advance first.
        private static IEnumerator WaitForChangesToLand(RivePanel panel)
        {
            if (panel.ThreadingMode == ThreadingMode.BackgroundThread)
            {
                for (int i = 0; i < 2; i++)
                {
                    yield return null;
                    panel.JoinAdvance();
                }
            }
            // The late pass after the last advance has recorded it by now.
            yield return null;
            if (panel.RenderTargetStrategy is RenderTargetStrategy strategy)
            {
                foreach (Renderer renderer in strategy.RenderersForTests)
                {
                    renderer.SettleRecordsForTests();
                }
            }
            yield return new WaitForEndOfFrame();
        }

        private static bool HasContent(RenderTexture texture)
        {
            if (texture == null)
            {
                return false;
            }
            Color32[] pixels = ReadBySampling(texture);
            for (int i = 0; i < pixels.Length; i += 7)
            {
                if (pixels[i].a != 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// Reads the panel's texture, rows from the bottom like ReadPixels. Where
        /// it can, straight from the GPU, without a Blit or RenderTexture.active,
        /// which on Vulkan with graphics jobs could read back another test's
        /// picture. Otherwise by sampling it into a new texture, since binding the
        /// panel's texture to read it directly can wipe what Rive drew on WebGL.
        private static Color32[] ReadBySampling(RenderTexture texture)
        {
            if (SystemInfo.supportsAsyncGPUReadback)
            {
                var request = UnityEngine.Rendering.AsyncGPUReadback.Request(texture, 0, TextureFormat.RGBA32);
                request.WaitForCompletion();
                if (!request.hasError)
                {
                    return request.GetData<Color32>().ToArray();
                }
            }
            var copy = new RenderTexture(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(texture, copy);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = copy;
            var read = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
            read.Apply(false);
            RenderTexture.active = previous;
            copy.Release();
            UnityEngine.Object.Destroy(copy);
            Color32[] pixels = read.GetPixels32();
            UnityEngine.Object.Destroy(read);
            return pixels;
        }

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            m_testAssetLoadingManager = new TestAssetLoadingManager();

            // Important: Make sure the resolution is set to a number with a power of 2 (e.g. 512, 1024, 2048, etc.) otherwise, unity will resize the saved image
            // - Make sure the images are saved as and set to RGBA32 in the Unity editor
            // - Make sure the images have Read/Write enabled in the Unity editor
            // - Set captureGolden to true to generate golden images.
            m_goldenHelper = new GoldenTestHelper(assetLoadingManager: m_testAssetLoadingManager, referenceImagesPath: "Packages/app.rive.rive-unity.tests/PlayModeTests/Components/Goldens/ReferenceImages", captureGolden: false, maxResolution: 512, savedImageFormat: GoldenTestHelper.SavedImageFormatType.PNG);

        }

        private readonly SceneLeakGuard m_leakGuard = new SceneLeakGuard();

        [SetUp]
        public void Setup()
        {
            m_camera = new GameObject("Camera").AddComponent<Camera>();
            m_camera.tag = "MainCamera";
            m_leakGuard.Begin();
        }

        // A golden that fails skips its own cleanup, and a panel or camera it
        // leaves behind breaks the tests after it.
        [UnityTearDown]
        public IEnumerator DestroyLeftovers()
        {
            if (m_leakGuard.End() > 0)
            {
                yield return null;
            }
        }

        [TearDown]
        public void TearDown()
        {
            m_goldenHelper.Cleanup();
            m_testAssetLoadingManager.UnloadAllAssets();
            DestroyObj(m_camera.gameObject);

        }


        private IEnumerator SetupTestPanel(PanelScenario testCase, ThreadingMode mode = ThreadingMode.MainThread)
        {
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                testCase.PanelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.DrawOptimization = DrawOptimizationOptions.DrawWhenChanged;
                    // Before the widgets load in Start.
                    panel.ThreadingMode = mode;
                },
                () => Assert.Fail($"Failed to load panel prefab at {testCase.PanelPrefabPath}")
            );

            testCase.ConfigurePanel(panel);
            yield return panel;
        }

        [UnityTest]
        public IEnumerator Panel_RendersOnFirstFrame([Values] ThreadingMode mode)
        {
            foreach (var testCase in GetTestCases())
            {
                var setupResult = SetupTestPanel(testCase, mode);
                yield return setupResult;
                var panel = (RivePanel)setupResult.Current;

                yield return WaitForPanelRenderSettled(panel, frames: 1);
                if (mode == ThreadingMode.BackgroundThread)
                {
                    // Like MainThread's settle frame. These check fit and layout, and a
                    // file that's already cached can land before the layout has.
                    yield return WaitForFirstFrame(panel, panel.GetComponentsInChildren<RiveWidget>());
                    yield return WaitForChangesToLand(panel);
                    yield return WaitForPanelRenderSettled(panel, frames: 1);
                }

                Assert.IsNotNull(panel.RenderTexture, "RenderTexture should be created on first frame");
                Assert.IsTrue(panel.RenderTexture.width > 0 && panel.RenderTexture.height > 0,
                    "RenderTexture should have valid dimensions");

                yield return m_goldenHelper.AssertWithRenderTexture(
                    testCase.GoldenId,
                    panel.RenderTexture
                );

                DestroyObj(panel.gameObject);
                yield return null;
            }
        }

        // A widget that doesn't fill its panel is clipped to its own rect.
        // Non-square, so a clip with width and height swapped draws past one
        // edge and stops short of the other.
        [UnityTest]
        public IEnumerator Widget_SmallerThanPanel_IsClippedToItsRect(
            [Values(800f, 300f)] float width,
            [Values] ThreadingMode mode)
        {
            float height = width == 800f ? 300f : 800f;
            var scenario = new PanelScenario(
                goldenId: null,
                panelPrefabPath: TestPrefabReferences.RivePanelWithSingleWidget,
                configurePanel: panel =>
                {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    // Cover overflows a widget this shape, so it needs the clip.
                    widget.Fit = Fit.Cover;
                    RectTransform rect = widget.GetComponent<RectTransform>();
                    rect.anchorMin = new Vector2(0.5f, 0.5f);
                    rect.anchorMax = new Vector2(0.5f, 0.5f);
                    rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.anchoredPosition = Vector2.zero;
                    rect.sizeDelta = new Vector2(width, height);
                });
            var setup = SetupTestPanel(scenario, mode);
            yield return setup;
            var panel = (RivePanel)setup.Current;
            RiveWidget clipped = panel.GetComponentInChildren<RiveWidget>();
            yield return WaitForFirstFrame(panel, clipped);
            yield return WaitForChangesToLand(panel);
            yield return WaitForPanelRenderSettled(panel, frames: 1);

            RenderTexture texture = panel.RenderTexture;
            Color32[] pixels = ReadBySampling(texture);
            Vector2 panelSize = panel.WidgetContainer.rect.size;
            float scaleX = texture.width / panelSize.x;
            float scaleY = texture.height / panelSize.y;
            // The widget is centred, so which way up the rows are doesn't matter.
            float halfWidth = width * 0.5f * scaleX;
            float halfHeight = height * 0.5f * scaleY;
            float centerX = texture.width * 0.5f;
            float centerY = texture.height * 0.5f;
            const float inset = 12f;

            byte Alpha(float x, float y) => pixels[(int)y * texture.width + (int)x].a;
            void Check(string where, float x, float y, bool drawn)
            {
                byte alpha = Alpha(x, y);
                if (drawn)
                {
                    Assert.Greater(alpha, 200, $"Should draw just inside the {where} edge of a {width}x{height} widget.");
                }
                else
                {
                    Assert.Less(alpha, 50, $"Shouldn't draw just outside the {where} edge of a {width}x{height} widget.");
                }
            }

            Check("left", centerX - halfWidth + inset, centerY, true);
            Check("right", centerX + halfWidth - inset, centerY, true);
            Check("bottom", centerX, centerY - halfHeight + inset, true);
            Check("top", centerX, centerY + halfHeight - inset, true);
            Check("left", centerX - halfWidth - inset, centerY, false);
            Check("right", centerX + halfWidth + inset, centerY, false);
            Check("bottom", centerX, centerY - halfHeight - inset, false);
            Check("top", centerX, centerY + halfHeight + inset, false);

            DestroyObj(panel.gameObject);
        }

        [UnityTest]
        public IEnumerator Panel_RendersOnFirstFrame_AlwaysDraw_MatchesGoldens()
        {
            foreach (var testCase in GetTestCases().Take(2))
            {
                var setupResult = SetupTestPanel(testCase);
                yield return setupResult;
                var panel = (RivePanel)setupResult.Current;

                panel.DrawOptimization = DrawOptimizationOptions.AlwaysDraw;

                yield return new WaitForEndOfFrame();

                Assert.IsNotNull(panel.RenderTexture, "RenderTexture should be created on first frame");
                Assert.IsTrue(panel.RenderTexture.width > 0 && panel.RenderTexture.height > 0,
                    "RenderTexture should have valid dimensions");

                yield return m_goldenHelper.AssertWithRenderTexture(
                    testCase.GoldenId,
                    panel.RenderTexture
                );

                DestroyObj(panel.gameObject);
                yield return null;
            }
        }


        [UnityTest]
        public IEnumerator Panel_RendersGpuCanvasContent()
        {
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                TestPrefabReferences.RivePanelWithSingleWidget,
                prefab =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(512, 512));
                    panel.DrawOptimization = DrawOptimizationOptions.DrawWhenChanged;
                },
                () => Assert.Fail($"Failed to load panel prefab at {TestPrefabReferences.RivePanelWithSingleWidget}")
            );

            Rive.Asset riveAsset = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_ore,
                asset => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_ore}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            Assert.IsNotNull(widget, "Expected a RiveWidget in the single-widget panel prefab.");
            widget.Fit = Fit.Contain;
            uint oreErrors = GpuCanvasDiagnostics.OreErrorCount;
            widget.Load(riveAsset);

            // The canvas replays on the render thread, so give it a second
            // frame rather than reading back whatever the first one had.
            yield return WaitForPanelRenderSettled(panel, frames: 2);
            Assert.AreEqual(oreErrors, GpuCanvasDiagnostics.OreErrorCount,
                "The script's GPU work should replay without Ore refusing any of it. The player log names what it refused.");

            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanelWithGpuCanvasContent",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
        }

        // A script that draws into context:canvas(). Vulkan and D3D12 need a
        // queue for this, or the canvas flush gets no command buffer.
        [UnityTest]
        public IEnumerator Panel_RendersScriptedCanvasContent([Values] ThreadingMode mode)
        {
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                TestPrefabReferences.RivePanelWithSingleWidget,
                prefab =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(256, 256));
                    panel.ThreadingMode = mode;
                },
                () => Assert.Fail($"Failed to load panel prefab at {TestPrefabReferences.RivePanelWithSingleWidget}")
            );

            Rive.Asset riveAsset = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_canvasContent,
                asset => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_canvasContent}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Fill;
            uint oreErrors = GpuCanvasDiagnostics.OreErrorCount;
            widget.Load(riveAsset);
            yield return RivePanelTestUtils.WaitForLoaded(widget);
            yield return WaitForPanelRenderSettled(panel, frames: 5);
            Assert.AreEqual(oreErrors, GpuCanvasDiagnostics.OreErrorCount,
                "The script's GPU work should replay without Ore refusing any of it. The player log names what it refused.");

            RenderTexture texture = panel.RenderTexture;
            Color32[] pixels = ReadBySampling(texture);
            Color32 square = pixels[(texture.height / 2) * texture.width + texture.width / 2];
            Color32 background = pixels[(texture.height / 10) * texture.width + texture.width / 10];
            // The script draws an orange square into the canvas over a dark blue clear.
            Assert.IsTrue(square.r > 180 && square.b < 120, $"The canvas's square should show in the middle. Got {square}.");
            Assert.IsTrue(background.b > background.r && background.a > 200, $"The canvas's clear color should show at the edge. Got {background}.");

            DestroyObj(panel.gameObject);
        }

        // A script that makes a new texture, view and bind group every frame,
        // plus a depth texture and view, like content that rebuilds its GPU
        // resources. Old ones wait on Luau's GC, so hundreds can be alive at
        // once. Backends with fixed view slots run out, and the draw drops to
        // the blue clear or Ore reports the refused view.
        [UnityTest]
        public IEnumerator Panel_KeepsRenderingGpuContentThatMakesViewsEveryFrame()
        {
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                TestPrefabReferences.RivePanelWithSingleWidget,
                prefab =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(64, 64));
                },
                () => Assert.Fail($"Failed to load panel prefab at {TestPrefabReferences.RivePanelWithSingleWidget}")
            );

            Rive.Asset riveAsset = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_oreViewChurn,
                asset => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_oreViewChurn}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Fill;
            uint oreErrors = GpuCanvasDiagnostics.OreErrorCount;
            widget.Load(riveAsset);
            yield return RivePanelTestUtils.WaitForLoaded(widget);

            // Comfortably past the 1024 view slots D3D12 starts with.
            const int frames = 1500;
            for (int i = 0; i < frames; i++)
            {
                yield return null;
            }
            yield return WaitForPanelRenderSettled(panel, frames: 2);

            RenderTexture texture = panel.RenderTexture;
            Color32[] pixels = ReadBySampling(texture);
            Color32 middle = pixels[(texture.height / 2) * texture.width + texture.width / 2];
            Assert.IsTrue(middle.r > 180 && middle.b < 120,
                $"After {frames} frames the script's orange texture should still draw over the blue clear. Got {middle}.");
            Assert.AreEqual(oreErrors, GpuCanvasDiagnostics.OreErrorCount,
                "The script's GPU work should replay without Ore refusing any of it. The player log names what it refused.");

            DestroyObj(panel.gameObject);
        }


        [UnityTest]
        public IEnumerator RivePanel_RendersAfterRenderPipelineHandlerDestroyed_SimulatesUnityAsLibraryReload()
        {
            var scenario = new PanelScenario(
                goldenId: "RivePanelWithMultipleWidgets",
                panelPrefabPath: TestPrefabReferences.RivePanelWithMultipleWidgets);

            // First runEmbedded to confirm the panel renders as expected.
            var setup1 = SetupTestPanel(scenario);
            yield return setup1;
            var panel1 = (RivePanel)setup1.Current;

            yield return WaitForPanelRenderSettled(panel1, frames: 1);
            yield return m_goldenHelper.AssertWithRenderTexture(scenario.GoldenId, panel1.RenderTexture);

            // Simulate calling unloadApplication by destroying the handler GameObject so the next session
            // has to lazily recreate it.
            var handlerMb = RenderPipelineHelper.CurrentHandler as MonoBehaviour;
            Assert.IsNotNull(handlerMb, "handler should exist.");
            DestroyObj(handlerMb.gameObject);
            DestroyObj(panel1.gameObject);
            yield return null;

            // Simulate runEmbedded by creating a brand new panel. The panel should render the same. The
            // white-square regression would fail this.
            var setup2 = SetupTestPanel(scenario);
            yield return setup2;
            var panel2 = (RivePanel)setup2.Current;

            yield return WaitForPanelRenderSettled(panel2, frames: 2);
            yield return m_goldenHelper.AssertWithRenderTexture(scenario.GoldenId, panel2.RenderTexture);

            DestroyObj(panel2.gameObject);
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator Panel_WidgetLoad_WhenNativeUnavailable_ThrowsManagedException()
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                prefab =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(800, 600));
                    panel.DrawOptimization = DrawOptimizationOptions.DrawWhenChanged;
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Assert.IsNotNull(panel, "Expected panel prefab to instantiate.");

            var widget = panel.GetComponentInChildren<RiveWidget>();
            Assert.IsNotNull(widget, "Expected a RiveWidget in the single-widget panel prefab.");

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_sophiaHud;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                asset => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            Assert.IsNotNull(riveAsset, $"Expected test asset at path {riveAssetPath} to load.");

            var previousLogger = DebugLogger.Instance;
            var mockLogger = new MockLogger();
            DebugLogger.Instance = mockLogger;

            try
            {
                // We force the native plugin to be unavailable by setting the availability override to false.
                // The editor shouldn't crash. 
                using (NativeUsageGuard.SetAvailabilityOverrideForScope(false))
                {
                    Assert.IsFalse(NativeUsageGuard.IsNativeAvailable);
                    Assert.Throws<InvalidOperationException>(() => widget.Load(riveAsset));
                }

                Assert.IsTrue(NativeUsageGuard.IsNativeAvailable, "The native plugin should be available after the availability override scope is disposed.");

            }
            finally
            {
                DebugLogger.Instance = previousLogger;
            }

            yield return null;

            DestroyObj(panel.gameObject);
            yield return null;
        }
#endif

        [UnityTest]
        public IEnumerator Panel_TransformChanges_MaintainsRenderTexture()
        {
            var transformTests = new (string name, Action<Transform> action)[]
            {
                // We check that the render texture remains the same after each transform change because if the RectTransform to RenderTransform conversion is working correctly, the positions of the RiveWidgets within the panel should not be affected by rotation, scale, or position changes.
                // Depending on how the conversion is done, if handled incorrectly, rotating the panel may cause widget positions to shift.
                (name: "RotateX", action: (Transform t) => t.rotation = Quaternion.Euler(45, 0, 0)),
                (name: "RotateY", action: (Transform t) => t.rotation = Quaternion.Euler(0, 45, 0)),
                (name: "RotateZ", action: (Transform t) => t.rotation = Quaternion.Euler(0, 0, 45)),
                (name: "RotateAll", action: (Transform t) => t.rotation = Quaternion.Euler(30, 45, 60)),
                (name: "Scale", action: (Transform t) => t.localScale = new Vector3(3f, 3f, 3f)),
                (name: "Position", action: (Transform t) => t.position = new Vector3(100, -50, 25))
            };

            // Only test the panel scenarios where IncludeInTransformChangeTests is true
            PanelScenario[] transformTestCases = GetTestCases().Where(testCase => testCase.IncludeInTransformChangeTests).ToArray();

            Assert.Greater(transformTestCases.Length, 0, "No test cases found with IncludeInTransformChangeTests set to true");



            foreach (var testCase in transformTestCases)
            {
                var setupResult = SetupTestPanel(testCase);
                yield return setupResult;
                var panel = (RivePanel)setupResult.Current;
                panel.DrawOptimization = DrawOptimizationOptions.DrawWhenChanged;

                yield return new WaitForEndOfFrame();
                if (testCase.WaitCondition != null)
                {
                    yield return testCase.WaitCondition;
                }

                // Capture initial render
                yield return m_goldenHelper.AssertWithRenderTexture(
                    testCase.GoldenId,
                    panel.RenderTexture
                );

                // Test each transform change
                foreach (var test in transformTests)
                {
                    test.action(panel.transform);

                    // The render texture should remain unchanged
                    yield return m_goldenHelper.AssertWithRenderTexture(
                        testCase.GoldenId,
                        panel.RenderTexture
                    );
                }

                DestroyObj(panel.gameObject);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AtlasStrategy_MultiplePanels_ShareSingleRenderTexture()
        {
            // Create and configure the atlas strategy
            var atlasStrategy = new GameObject("AtlasStrategy").AddComponent<AtlasRenderTargetStrategy>();
            atlasStrategy.Configure(
                startingSize: new Vector2Int(1048, 1024),
                maxAtlasSize: new Vector2Int(1048, 1024),
                maxResolutionPerPanel: 512,
                padding: 2
            );

            var panels = new List<RivePanel>();

            var testCases = GetTestCases().Take(3).ToArray();

            // Create multiple panels using our test cases
            foreach (var testCase in testCases)
            {
                var setupResult = SetupTestPanel(testCase);
                yield return setupResult;
                var panel = (RivePanel)setupResult.Current;

                // Assign the atlas strategy to each panel
                panel.RenderTargetStrategy = atlasStrategy;
                panels.Add(panel);

                if (testCase.WaitCondition != null)
                {
                    yield return testCase.WaitCondition;
                }

                panel.StartRendering();

                Assert.IsTrue(panel.IsRendering, "Panel should be rendering");
            }

            yield return null;

            // Wait for all panels to render
            yield return new WaitForEndOfFrame();

            // Verify that all panels are using the same render texture (the atlas)
            var atlasTexture = panels[0].RenderTexture;
            Assert.IsNotNull(atlasTexture, "Atlas texture should be created");

            foreach (var panel in panels)
            {
                Assert.AreEqual(atlasTexture, panel.RenderTexture,
                    "All panels should share the same atlas texture");
            }

            // Verify that the atlas contains all panel renders
            yield return m_goldenHelper.AssertWithRenderTexture(
                CustomTestCases.AtlasStrategy_Renders_MultiplePanels,
                atlasTexture
            );

            // Cleanup
            foreach (var panel in panels)
            {
                DestroyObj(panel.gameObject);
            }
            DestroyObj(atlasStrategy.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator PooledStrategy_HandlesMultipleAspectRatios()
        {
            int maxPoolSize = 3;
            var pooledStrategy = new GameObject("PooledStrategy").AddComponent<PooledRenderTargetStrategy>();
            pooledStrategy.Configure(
                textureSize: new Vector2Int(512, 512),
                initialPoolSize: maxPoolSize,
                maxPoolSize: maxPoolSize,
                PooledRenderTargetStrategy.PoolOverflowBehavior.Fixed
            );

            var panels = new List<RivePanel>();

            // Test cases with different aspect ratios
            var aspectRatioTests = new (string prefabPath, Vector2 dimensions, string goldenId)[]
            {
                (TestPrefabReferences.RivePanelWithSingleWidget, new Vector2(1920, 1080), $"PooledStrategy_HandlesMultipleAspectRatios_{nameof(TestPrefabReferences.RivePanelWithSingleWidget)}_1920x1080"),
                (TestPrefabReferences.RivePanelWithSingleWidget, new Vector2(1080, 1920), $"PooledStrategy_HandlesMultipleAspectRatios_{nameof(TestPrefabReferences.RivePanelWithSingleWidget)}_1080x1920"),
                (TestPrefabReferences.RivePanelWithMultipleWidgets, new Vector2(1000, 1000), $"PooledStrategy_HandlesMultipleAspectRatios_{nameof(TestPrefabReferences.RivePanelWithMultipleWidgets)}_1000x1000"),
            };

            // We create panels with different aspect ratios
            foreach (var test in aspectRatioTests)
            {
                var setupResult = SetupTestPanel(new PanelScenario(
                    goldenId: test.goldenId,
                    panelPrefabPath: test.prefabPath,
                    configurePanel: (panel) =>
                    {
                        panel.SetDimensions(test.dimensions);
                        panel.RenderTargetStrategy = pooledStrategy;

                        if (test.prefabPath == TestPrefabReferences.RivePanelWithSingleWidget)
                        {
                            // Get the widget and set the fit mode to fill so we can see the effect of the different aspect ratios
                            var widget = panel.GetComponentInChildren<RiveWidget>();
                            widget.Fit = Fit.Fill;
                        }


                    }
                ));

                yield return setupResult;
                var panel = (RivePanel)setupResult.Current;
                panels.Add(panel);

                panel.StartRendering();
                Assert.IsTrue(panel.IsRendering, "Panel should be rendering");
            }

            yield return new WaitForEndOfFrame();

            // Verify all render textures are 512x512 (maxResolutionPerPanel)
            for (int i = 0; i < panels.Count; i++)
            {
                var panel = panels[i];
                Assert.IsNotNull(panel.RenderTexture, "Panel should have a render texture");
                Assert.AreEqual(512, panel.RenderTexture.width, "Render texture width should be 512");
                Assert.AreEqual(512, panel.RenderTexture.height, "Render texture height should be 512");

                yield return m_goldenHelper.AssertWithRenderTexture(
                    aspectRatioTests[i].goldenId,
                    panel.RenderTexture
                );

            }

            // Verify we're reusing textures from the pool (should have 3 or fewer unique textures)
            var uniqueTextures = panels
                .Select(p => p.RenderTexture)
                .Distinct()
                .Count();
            Assert.LessOrEqual(uniqueTextures, maxPoolSize, "Should not create more textures than pool size");

            // Cleanup
            foreach (var panel in panels)
            {
                DestroyObj(panel.gameObject);
            }
            DestroyObj(pooledStrategy.gameObject);
            yield return null;
        }

        /// <summary>
        /// Tests that setting inputs on the initial frame (in the OnLoad callback) affects the visuals
        /// </summary>
        /// <returns></returns>
        [UnityTest]
        public IEnumerator PanelWithInitialFrameInputs_AffectsVisuals()
        {
            // This example fires the "Ready" trigger, which displays the 'Ready' text on the artboard
            // It should be visible in the golden image

            var setupResult = SetupTestPanel(new PanelScenario(
                goldenId: "RivePanel_WithInitialFrameInputs_FireTrigger_AffectsVisuals",
                panelPrefabPath: TestPrefabReferences.RivePanelWithInitialFrameInputs,
                configurePanel: (panel) =>
                {
                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    widget.OnWidgetStatusChanged += () =>
                    {
                        if (widget.Status == WidgetStatus.Loaded)
                        {
                            widget.StateMachine.GetTrigger("Ready")?.Fire();
                        }
                    };
                }
            ));
            yield return setupResult;
            var panel = (RivePanel)setupResult.Current;

            yield return new WaitForEndOfFrame();

            // Verify that the initial frame inputs have affected the visuals
            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_WithInitialFrameInputs_FireTrigger_AffectsVisuals",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            yield return null;
        }


        [UnityTest]
        public IEnumerator RivePanel_Supports_AssetSwapping()
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;

            // Spawn the panel
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(1920, 1080));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );


            // Load the test rive file
            Asset riveAsset = null;

            string riveAssetPath = TestAssetReferences.riv_asset_swapping_test;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(riveAssetPath,
             (asset) => riveAsset = asset,
             () => Assert.Fail($"Failed to load asset at {riveAssetPath}"));




            // Load the dog image asset we'll be swapping in
            string dogImagePath = TestAssetReferences.imageasset_dog1_asset_swapping;
            ImageOutOfBandAsset dogImageAsset = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<ImageOutOfBandAsset>(dogImagePath,
             (asset) => dogImageAsset = asset,
             () => Assert.Fail($"Failed to load asset at {dogImagePath}"));


            // <-- Panel setup -->
            var widget = panel.GetComponentInChildren<RiveWidget>();

            widget.Fit = Fit.Layout;



            // <-- Case 1 -->

            // First test without using the callback
            File file1 = File.Load(riveAsset);

            widget.Load(file1);

            yield return new WaitForEndOfFrame();

            // Test that it shows up on the first frame

            Assert.IsNotNull(panel.RenderTexture, "RenderTexture should be created on first frame with the images");

            string expectedDefaultImageGoldenId = "RivePanel_WithoutCallback_LoadsDefaultEmbeddedAndReferencedAssets";

            yield return m_goldenHelper.AssertWithRenderTexture(
                expectedDefaultImageGoldenId,
                panel.RenderTexture
            );

            dogImageAsset.Load();

            bool HandleReferencedAssetLoading(EmbeddedAssetReference assetReference)
            {
                // Set both images in the Rive file to the dog image
                if (assetReference is ImageEmbeddedAssetReference imageAssetReference)
                {
                    imageAssetReference.SetImage(dogImageAsset);
                    return true;
                }

                return false;
            }


            // <-- Case 2 -->

            File file2 = File.Load(riveAsset, HandleReferencedAssetLoading);
            widget.Load(file2);

            yield return null;

            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_WithCallback_UpdatesImages_ForEmbeddedAndReferencedAssets",
                panel.RenderTexture
            );



            // <-- Case 3 -->

            // Test that handling the assets in the callback but not setting them works
            // We expect the images to be unset in the visual. We're making sure sure that embedded images are not shown if the user chooses not to set them in the callback.


            bool HandleReferencedAssetLoadingWithoutSetting(EmbeddedAssetReference assetReference)
            {
                return true;
            }

            File file3 = File.Load(riveAsset, HandleReferencedAssetLoadingWithoutSetting);
            widget.Load(file3);

            yield return null;

            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_WithCallback_UnsetsImages_ForEmbeddedAndReferencedAssets",
                panel.RenderTexture
            );




            // <-- Case 4 -->
            // Finally, test that if the user loads the file with a callback but uses fallback assets, the fallback assets assigned in the unity editor are used if the user doesn't handle the assets in the callback.

            bool HandleReferencedAssetLoadingWithFallback(EmbeddedAssetReference assetReference)
            {
                return false;
            }

            File file4 = File.Load(riveAsset, HandleReferencedAssetLoadingWithFallback, fallbackToAssignedAssets: true);
            widget.Load(file4);

            yield return null;

            // It should return the same as the default image
            yield return m_goldenHelper.AssertWithRenderTexture(
                expectedDefaultImageGoldenId,
                panel.RenderTexture
            );




            // <-- Cleanup -->

            DestroyObj(panel.gameObject);
            file1?.Dispose();
            file2?.Dispose();
            file3?.Dispose();
            file4?.Dispose();

        }

#if RIVE_USING_URP
        /// <summary>
        /// Tests that the panel continues to render and update correctly after changing quality settings. Updating quality settings can cause the scriptable renderer to change, which can cause issues if the panel or pipeline renderer doesn't handle it correctly (e.g. not recreating render textures, not handling render pipeline events, etc.), so this verifies that the package accounts for this.
        /// </summary>
        [UnityTest]
        public IEnumerator RivePanel_RendersAsExpected_After_QualitySettingsChange()
        {
            int originalQualityLevel = QualitySettings.GetQualityLevel();
            RenderPipelineAsset originalPipeline = GraphicsSettings.currentRenderPipeline;
            int targetQualityLevel = FindAlternativeQualityLevelWithDifferentRenderPipeline(originalQualityLevel);

            if (targetQualityLevel < 0)
            {
                Assert.Ignore(
                    "This URP golden test requires at least two quality levels with different render pipeline assets."
                );
            }


            RenderPipelineAsset targetPipeline = QualitySettings.GetRenderPipelineAssetAt(targetQualityLevel);

            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            File firstFile = null;
            File secondFile = null;

            try
            {
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                    panelPrefabPath,
                    (prefab) =>
                    {
                        var panelObj = UnityEngine.Object.Instantiate(prefab);
                        panel = panelObj.GetComponent<RivePanel>();
                        panel.SetDimensions(new Vector2(800, 600));
                    },
                    () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
                );

                var widget = panel.GetComponentInChildren<RiveWidget>();
                Assert.IsNotNull(widget, "Expected a RiveWidget in the single-widget panel prefab.");

                Asset firstAsset = null;
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                    TestAssetReferences.riv_asset_databinding_test,
                    (asset) => firstAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_asset_databinding_test}")
                );

                firstFile = File.Load(firstAsset);
                widget.Load(firstFile);
                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

                yield return RivePanelTestUtils.WaitForLoaded(widget);
                yield return WaitForPanelRenderSettled(panel, frames: 1);

                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_DataBinding_InitialFrame",
                    panel.RenderTexture
                );

                QualitySettings.SetQualityLevel(targetQualityLevel, true);
                yield return WaitForRenderPipelineChange(targetPipeline);

                Assert.AreNotEqual(
                    originalPipeline,
                    GraphicsSettings.currentRenderPipeline,
                    "Expected the active render pipeline to change after switching quality settings."
                );

                Asset secondAsset = null;
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                    TestAssetReferences.riv_image_db_test,
                    (asset) => secondAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_image_db_test}")
                );

                secondFile = File.Load(secondAsset);
                widget.Fit = Fit.Contain;
                widget.Load(secondFile);
                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

                yield return RivePanelTestUtils.WaitForLoaded(widget);
                yield return WaitForPanelRenderSettled(panel, frames: 1);

                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_InitialState_NoImage",
                    panel.RenderTexture
                );

                QualitySettings.SetQualityLevel(originalQualityLevel, true);
                yield return WaitForRenderPipelineChange(originalPipeline);
            }
            finally
            {
                QualitySettings.SetQualityLevel(originalQualityLevel, true);
                secondFile?.Dispose();
                firstFile?.Dispose();
                if (panel != null)
                {
                    DestroyObj(panel.gameObject);
                }
            }
        }
#endif

        [UnityTest]
        public IEnumerator RivePanel_RendersAfterRenderCameraDisabledAndNewCameraActivated()
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            File firstFile = null;
            File secondFile = null;
            Camera secondaryCamera = null;
            Texture2D beforeSnapshot = null;
            Texture2D afterSnapshot = null;

            try
            {
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                    panelPrefabPath,
                    (prefab) =>
                    {
                        var panelObj = UnityEngine.Object.Instantiate(prefab);
                        panel = panelObj.GetComponent<RivePanel>();
                        panel.SetDimensions(new Vector2(800, 600));
                    },
                    () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
                );

                var widget = panel.GetComponentInChildren<RiveWidget>();
                Assert.IsNotNull(widget, "Expected a RiveWidget in the single-widget panel prefab.");

                // --- Load file A and verify initial render ---
                Asset firstAsset = null;
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                    TestAssetReferences.riv_sophiaHud,
                    (asset) => firstAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_sophiaHud}")
                );

                firstFile = File.Load(firstAsset);
                widget.Load(firstFile);

                yield return RivePanelTestUtils.WaitForLoaded(widget);
                yield return WaitForChangesToLand(panel);

                Assert.IsNotNull(panel.RenderTexture, "RenderTexture should exist after loading file A");
                bool hasContentBeforeSwitch = CheckRenderTextureHasContent(panel.RenderTexture);
                Assert.IsTrue(hasContentBeforeSwitch, "Render texture should have visible content with file A");

                beforeSnapshot = CaptureRenderTexture(panel.RenderTexture);

                // Now we're going to simulate a scenario where the render camera is disabled and a new camera is activated.
                // The render pipeline handler has latched onto the original camera as its RenderCamera.
                // Disabling it and enabling a new camera should NOT break rendering.
                // If it does, it will likely be because the render pipeline handler is holding onto the original camera and not updating its RenderCamera property.
                var secondaryCameraObj = new GameObject("SecondaryCamera");
                secondaryCamera = secondaryCameraObj.AddComponent<Camera>();
                secondaryCamera.clearFlags = CameraClearFlags.SolidColor;
                secondaryCamera.backgroundColor = UnityEngine.Color.black;
                secondaryCamera.depth = m_camera.depth + 1;
                secondaryCamera.enabled = false;

                m_camera.enabled = false;
                secondaryCamera.enabled = true;

                yield return null;

                // --- Load file B and verify the render texture updates ---
                Asset secondAsset = null;
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                    TestAssetReferences.riv_ratingAnimationWithEvents,
                    (asset) => secondAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_ratingAnimationWithEvents}")
                );

                secondFile = File.Load(secondAsset);
                widget.Load(secondFile);

                yield return RivePanelTestUtils.WaitForLoaded(widget);
                yield return WaitForChangesToLand(panel);

                Assert.IsNotNull(panel.RenderTexture, "RenderTexture should still exist after camera switch and file swap");
                bool hasContentAfterSwitch = CheckRenderTextureHasContent(panel.RenderTexture);
                Assert.IsTrue(hasContentAfterSwitch, "Render texture should have visible content after camera switch and loading file B");

                afterSnapshot = CaptureRenderTexture(panel.RenderTexture);
                Assert.IsFalse(
                    AreTexturesIdentical(beforeSnapshot, afterSnapshot),
                    "Render texture should differ after switching to a different Rive file"
                );
            }
            finally
            {
                secondFile?.Dispose();
                firstFile?.Dispose();
                if (afterSnapshot != null) DestroyObj(afterSnapshot);
                if (beforeSnapshot != null) DestroyObj(beforeSnapshot);
                if (secondaryCamera != null) DestroyObj(secondaryCamera.gameObject);
                if (panel != null) DestroyObj(panel.gameObject);
            }
        }

        private static Texture2D CaptureRenderTexture(RenderTexture rt)
        {
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            tex.SetPixels32(ReadBySampling(rt));
            tex.Apply();
            return tex;
        }

        private static bool AreTexturesIdentical(Texture2D a, Texture2D b)
        {
            if (a.width != b.width || a.height != b.height) return false;
            var pixelsA = a.GetPixels32();
            var pixelsB = b.GetPixels32();
            if (pixelsA.Length != pixelsB.Length) return false;
            for (int i = 0; i < pixelsA.Length; i++)
            {
                if (pixelsA[i].r != pixelsB[i].r || pixelsA[i].g != pixelsB[i].g ||
                    pixelsA[i].b != pixelsB[i].b || pixelsA[i].a != pixelsB[i].a)
                    return false;
            }
            return true;
        }

        [UnityTest]
        public IEnumerator RivePanel_RemoveAndAddWidget_MaintainsVisuals()
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(800, 600));
                    panel.DrawOptimization = DrawOptimizationOptions.DrawWhenChanged;
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_sophiaHud;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );


            widget.Load(riveAsset);

            yield return RivePanelTestUtils.WaitForLoaded(widget);
            yield return WaitForChangesToLand(panel);

            // Check that the texture has non-transparent content. When nothing is loaded in the widget, the texture is transparent.
            bool hasInitialContent = CheckRenderTextureHasContent(panel.RenderTexture);
            Assert.IsTrue(hasInitialContent, "Initial render texture should have visible content");



            // Remove the widget from panel
            widget.transform.SetParent(null);
            yield return WaitForChangesToLand(panel);

            Assert.IsFalse(panel.ContainsWidget(widget), "Widget should be unregistered after removal");

            // Check that the texture is transparent after removing the widget
            bool hasContentAfterRemove = CheckRenderTextureHasContent(panel.RenderTexture);
            Assert.IsFalse(hasContentAfterRemove, "Render texture should be transparent after removing widget");

            // Add the widget back to the panel
            widget.transform.SetParent(panel.transform);
            yield return WaitForChangesToLand(panel);

            Assert.IsTrue(panel.ContainsWidget(widget), "Widget should be automatically re-registered when added back to panel");

            // Check that the texture has non-transparent content after re-adding
            bool hasContentAfterReAdd = CheckRenderTextureHasContent(panel.RenderTexture);
            Assert.IsTrue(hasContentAfterReAdd, "Render texture should have visible content after re-adding widget");


            // Cleanup
            DestroyObj(panel.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator RivePanel_RemoveAndAddWidget_AlwaysDraw_UpdatesRenderTexture()
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(800, 600));
                    panel.DrawOptimization = DrawOptimizationOptions.AlwaysDraw;
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_sophiaHud;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            widget.Load(riveAsset);

            yield return RivePanelTestUtils.WaitForLoaded(widget);
            yield return WaitForChangesToLand(panel);

            bool hasInitialContent = CheckRenderTextureHasContent(panel.RenderTexture);
            Assert.IsTrue(hasInitialContent, "Initial render texture should have visible content");

            // Remove the widget from panel.
            widget.transform.SetParent(null);
            yield return WaitForChangesToLand(panel);

            Assert.IsFalse(panel.ContainsWidget(widget), "Widget should be unregistered after removal");

            bool hasContentAfterRemove = CheckRenderTextureHasContent(panel.RenderTexture);
            Assert.IsFalse(hasContentAfterRemove, "Render texture should be transparent after removing widget");

            // Add the widget back to the panel.
            widget.transform.SetParent(panel.transform);
            yield return WaitForChangesToLand(panel);

            Assert.IsTrue(panel.ContainsWidget(widget), "Widget should be automatically re-registered when added back to panel");

            bool hasContentAfterReAdd = CheckRenderTextureHasContent(panel.RenderTexture);
            Assert.IsTrue(hasContentAfterReAdd, "Render texture should have visible content after re-adding widget");

            DestroyObj(panel.gameObject);
            yield return null;
        }


        /// <summary>
        /// Checks if the given RenderTexture has any non-transparent content.
        /// </summary>
        private static bool CheckRenderTextureHasContent(RenderTexture rt)
        {
            if (rt == null) return false;

            // Check if any pixels have non-zero alpha
            foreach (Color32 pixel in ReadBySampling(rt))
            {
                if (pixel.a > 2)
                {
                    return true;
                }
            }
            return false;
        }

#if RIVE_USING_URP
        private static int FindAlternativeQualityLevelWithDifferentRenderPipeline(int currentQualityLevel)
        {
            RenderPipelineAsset currentPipeline = QualitySettings.GetRenderPipelineAssetAt(currentQualityLevel);

            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                if (i == currentQualityLevel)
                {
                    continue;
                }

                RenderPipelineAsset candidatePipeline = QualitySettings.GetRenderPipelineAssetAt(i);
                if (candidatePipeline != null && !ReferenceEquals(candidatePipeline, currentPipeline))
                {
                    return i;
                }
            }

            return -1;
        }

        private static IEnumerator WaitForRenderPipelineChange(RenderPipelineAsset expectedPipeline, float timeoutSeconds = 2f)
        {
            float elapsedTime = 0f;
            while (elapsedTime < timeoutSeconds)
            {
                if (ReferenceEquals(GraphicsSettings.currentRenderPipeline, expectedPipeline))
                {
                    yield break;
                }

                yield return null;
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.unscaledDeltaTime > 0f ? Time.unscaledDeltaTime : 0.016f;
            }

            Assert.AreEqual(
                expectedPipeline,
                GraphicsSettings.currentRenderPipeline,
                "Timed out waiting for the quality settings change to apply the expected render pipeline asset."
            );
        }
#endif

        [UnityTest]
        public IEnumerator DataBinding_InitialFrame_ShowsExpectedValues([Values] ThreadingMode mode)
        {
            // Spawn the panel
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            // Load the test rive file with data binding
            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_asset_databinding_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            // Configure the widget to use data binding
            var widget = panel.GetComponentInChildren<RiveWidget>();
            File riveFile = File.Load(riveAsset);
            widget.Load(riveFile);
            widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

            // Wait for the widget to load
            yield return WaitForFirstFrame(panel, widget);

            // Verify the initial frame shows the default data binding values
            yield return WaitForChangesToLand(panel);
            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_DataBinding_InitialFrame",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            riveFile?.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator DataBinding_ChangingValues_InOnWidgetStatusChanged_AffectsVisuals_OnFirstFrame([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_asset_databinding_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            File riveFile = File.Load(riveAsset);

            widget.OnWidgetStatusChanged += () =>
            {
                if (widget.Status == WidgetStatus.Loaded)
                {
                    if (widget.StateMachineHandle != null)
                    {
                        // The same changes through handles.
                        BoundValues.SetString(widget, "name", "Golden Test User");
                        BoundValues.SetNumber(widget, "age", 99);
                        BoundValues.SetBoolean(widget, "agreedToTerms", true);
                        BoundValues.SetColor(widget, "favColor", new UnityEngine.Color(1, 0, 0, 1));
                        BoundValues.SetEnum(widget, "country", "japan");
                        BoundValues.SetString(widget, "favDrink/name", "Coffee");
                        return;
                    }
                    var viewModelInstance = widget.StateMachine.ViewModelInstance;
                    Assert.IsNotNull(viewModelInstance, "Expected viewModelInstance to be set");

                    // Change string property
                    var nameProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>("name");
                    if (nameProp != null)
                    {
                        nameProp.Value = "Golden Test User";
                    }

                    // Change number property
                    var ageProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>("age");
                    if (ageProp != null)
                    {
                        ageProp.Value = 99;
                    }

                    // Change boolean property
                    var agreedTermsProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>("agreedToTerms");
                    if (agreedTermsProp != null)
                    {
                        agreedTermsProp.Value = true;
                    }

                    // Change color property
                    var favColorProp = viewModelInstance.GetProperty<ViewModelInstanceColorProperty>("favColor");
                    if (favColorProp != null)
                    {
                        favColorProp.Value = new UnityEngine.Color(1, 0, 0, 1); // Bright red
                    }

                    // Change enum property
                    var countryProp = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>("country");

                    Assert.IsNotNull(countryProp, "Expected countryProp to be a ViewModelInstanceEnumProperty");

                    countryProp.Value = "japan";


                    // Handle child view model properties
                    var favDrink = viewModelInstance.GetProperty<ViewModelInstance>("favDrink");
                    Assert.IsNotNull(favDrink, "Expected favDrink to be a ViewModelInstance");

                    var drinkTypeProp = favDrink.GetProperty<ViewModelInstanceStringProperty>("name");

                    Assert.IsNotNull(drinkTypeProp, "Expected drinkTypeProp to be a ViewModelInstanceStringProperty");

                    drinkTypeProp.Value = "Coffee";


                }
            };

            widget.Load(riveFile);
            widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

            // Wait for the widget to load and data to be set
            yield return WaitForFirstFrame(panel, widget);

            // Verify that changing values on initial frame affected the visuals
            yield return WaitForChangesToLand(panel);
            yield return m_goldenHelper.AssertWithRenderTexture(
                "DataBinding_ChangingValues_InOnWidgetStatusChanged_AffectsVisuals_OnFirstFrame",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            riveFile?.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator DataBinding_DifferentInstance_ShowsExpectedVisuals([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            // Load the test rive file with data binding
            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_asset_databinding_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            // Get multiple widgets from the panel
            var widget = panel.GetComponentInChildren<RiveWidget>();

            // Instead of the default instance (Steve), let's use the "Jane" instance
            File riveFile = File.Load(riveAsset);
            widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindSelected;
            widget.ViewModelInstanceName = "Jane";
            widget.Load(riveFile);


            // Wait for the widget to load and data to be set
            yield return WaitForFirstFrame(panel, widget);


            // Verify that the instance shows different initial values from the default
            yield return WaitForChangesToLand(panel);
            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_DataBinding_DifferentInstance_ShowsExpectedVisuals",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            riveFile?.Dispose();
            yield return null;
        }

        /// <summary>
        /// We let AutoBindDefault fill the globals with their defaults, then rebind with overrides and confirm the pixels follow.
        /// </summary>
        [UnityTest]
        public IEnumerator DataBinding_GlobalViewModels_ShowExpectedVisuals([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_global_variables_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Contain;

            File riveFile = File.Load(riveAsset);

            try
            {
                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;
                widget.Load(riveFile);

                yield return WaitForFirstFrame(panel, widget);

                // We haven't initialized any custom globals yet, so every one of them holds its default instance.
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_GlobalViewModels_Defaults",
                    panel.RenderTexture
                );

                // Binding requires a main instance. The widget already made one, so we hand it back
                // rather than replacing what is on screen.
                bool bound;
                if (widget.StateMachineHandle != null)
                {
                    FileHandle file = widget.FileHandle;
                    StateMachineHandle stateMachine = widget.StateMachineHandle;
                    // Null keeps the main instance AutoBindDefault bound.
                    Future bind = stateMachine.BindViewModelInstanceAsync(
                        null,
                        new Dictionary<string, ViewModelInstanceHandle>
                        {
                            { "Colors", CreateColorsGlobal(file, new Color32(255, 0, 255, 255)) },
                            { "Labels", file.GetViewModel("Labels").Instantiate("US") }
                        });
                    yield return bind;
                    bound = bind.Status == FutureStatus.Succeeded;
                }
                else
                {
                    var main = widget.StateMachine.ViewModelInstance;
                    Assert.IsNotNull(main, "AutoBindDefault should have bound a main instance.");

                    bound = widget.StateMachine.BindViewModelInstance(
                        main,
                        new Dictionary<string, ViewModelInstance>
                        {
                            { "Colors", CreateColorsGlobal(riveFile, new Color32(255, 0, 255, 255)) },
                            { "Labels", riveFile.GetViewModelByName("Labels").CreateInstanceByName("US") }
                        });
                }
                Assert.IsTrue(bound, "Binding the file's globals should succeed.");

                yield return new WaitForEndOfFrame();

                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_GlobalViewModels_Overridden",
                    panel.RenderTexture
                );
            }
            finally
            {
                DestroyObj(panel.gameObject);
                riveFile?.Dispose();
            }
        }

        /// <summary>
        /// Globals are bound per state machine, so two widgets can hold different instances of the
        /// same global types. We start them apart to confirm that, then give both the same instances and
        /// edit one of them, which should update both widgets together visually.
        /// </summary>
        [UnityTest]
        public IEnumerator DataBinding_GlobalViewModels_SharedInstance_IsVisibleInEveryWidget([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_global_variables_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            // The prefab ships one widget. We add a second and split the panel between them so both
            // are visible in the same golden.
            var leftWidget = panel.GetComponentInChildren<RiveWidget>();
            var rightWidget = RivePanelTestUtils.CreateWidget<RiveWidget>("RightRiveWidget");
            rightWidget.transform.SetParent(panel.WidgetContainer, false);

            AnchorWidgetHorizontally(leftWidget, 0f, 0.5f);
            AnchorWidgetHorizontally(rightWidget, 0.5f, 1f);

            leftWidget.Fit = Fit.Contain;
            rightWidget.Fit = Fit.Contain;

            File riveFile = File.Load(riveAsset);

            try
            {
                leftWidget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;
                rightWidget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;
                leftWidget.Load(riveFile);
                rightWidget.Load(riveFile);

                if (mode == ThreadingMode.BackgroundThread)
                {
                    yield return WaitForFirstFrame(panel, leftWidget, rightWidget);
                }
                else
                {
                    yield return new WaitUntil(() =>
                        leftWidget.Status == WidgetStatus.Loaded && rightWidget.Status == WidgetStatus.Loaded);
                }

                Color32 magenta = new Color32(255, 0, 255, 255);
                Color32 teal = new Color32(0, 200, 90, 255);
                Color32 cyan = new Color32(0, 200, 255, 255);
                ViewModelInstance leftColors = null;
                ViewModelInstance leftLabels = null;
                ViewModelInstanceHandle leftColorsHandle = null;
                ViewModelInstanceHandle leftLabelsHandle = null;
                if (mode == ThreadingMode.BackgroundThread)
                {
                    // Both widgets' files are views of the one loaded file.
                    FileHandle file = leftWidget.FileHandle;
                    leftColorsHandle = CreateColorsGlobal(file, magenta);
                    leftLabelsHandle = file.GetViewModel("Labels").Instantiate("US");
                    Future leftBind = BindGlobals(leftWidget, leftColorsHandle, leftLabelsHandle);
                    Future rightBind = BindGlobals(
                        rightWidget,
                        CreateColorsGlobal(file, teal),
                        file.GetViewModel("Labels").Instantiate("EU"));
                    yield return ExpectBound(leftBind);
                    yield return ExpectBound(rightBind);
                }
                else
                {
                    leftColors = CreateColorsGlobal(riveFile, magenta);
                    leftLabels = riveFile.GetViewModelByName("Labels").CreateInstanceByName("US");

                    Assert.IsTrue(BindGlobals(leftWidget, leftColors, leftLabels));
                    Assert.IsTrue(BindGlobals(
                        rightWidget,
                        CreateColorsGlobal(riveFile, teal),
                        riveFile.GetViewModelByName("Labels").CreateInstanceByName("EU")));
                }

                yield return new WaitForEndOfFrame();

                // Each widget holds its own instances, so the two halves should show different colors.
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_GlobalViewModels_DivergentAcrossWidgets",
                    panel.RenderTexture
                );

                // We hand the right widget the instances the left one is already using, then edit them
                // once. Both halves should end up identical and the same color, in this case cyan.
                if (mode == ThreadingMode.BackgroundThread)
                {
                    Future shareBind = BindGlobals(rightWidget, leftColorsHandle, leftLabelsHandle);
                    leftColorsHandle.GetColorProperty("backgroundColor").SetValue(cyan);
                    yield return ExpectBound(shareBind);
                }
                else
                {
                    Assert.IsTrue(BindGlobals(rightWidget, leftColors, leftLabels));
                    leftColors.GetProperty<ViewModelInstanceColorProperty>("backgroundColor").Value32 =
                        cyan;
                }

                yield return new WaitForEndOfFrame();

                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_GlobalViewModels_SharedAcrossWidgets",
                    panel.RenderTexture
                );
            }
            finally
            {
                DestroyObj(panel.gameObject);
                riveFile?.Dispose();
            }
        }

        private static ViewModelInstance CreateColorsGlobal(File file, Color32 backgroundColor)
        {
            var instance = file.GetViewModelByName("Colors").CreateDefaultInstance();
            instance.GetProperty<ViewModelInstanceColorProperty>("backgroundColor").Value32 = backgroundColor;
            return instance;
        }

        // Binds a blank instance of the artboard's view model and returns its list.
        private static ListPropertyHandle BindBlankInstanceList(RiveWidget widget)
        {
            StateMachineHandle stateMachine = widget.StateMachineHandle;
            ViewModelInstanceHandle instance = stateMachine.Artboard.GetDefaultViewModel().InstantiateBlank();
            stateMachine.BindViewModelInstanceAsync(instance);
            return instance.GetListProperty("items");
        }

        private static ViewModelInstanceHandle NewTodo(ViewModelHandle todo, string text)
        {
            ViewModelInstanceHandle item = todo.InstantiateBlank();
            item.GetStringProperty("text").SetValue(text);
            return item;
        }

        private static ViewModelInstanceHandle CreateColorsGlobal(FileHandle file, Color32 backgroundColor)
        {
            var instance = file.GetViewModel("Colors").Instantiate();
            instance.GetColorProperty("backgroundColor").SetValue(backgroundColor);
            return instance;
        }

        private static Future BindGlobals(RiveWidget widget, ViewModelInstanceHandle colors, ViewModelInstanceHandle labels)
        {
            // Null keeps the main instance AutoBindDefault bound, so only the globals change.
            return widget.StateMachineHandle.BindViewModelInstanceAsync(
                null,
                new Dictionary<string, ViewModelInstanceHandle>
                {
                    { "Colors", colors },
                    { "Labels", labels }
                });
        }

        private static IEnumerator ExpectBound(Future bind)
        {
            yield return bind;
            Assert.AreEqual(FutureStatus.Succeeded, bind.Status, bind.Exception?.Message);
        }

        /// <summary>
        /// Rebinds a loaded widget's globals, reusing the main instance it already has so only the
        /// globals change.
        /// </summary>
        private static bool BindGlobals(RiveWidget widget, ViewModelInstance colors, ViewModelInstance labels)
        {
            var main = widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(main, "AutoBindDefault should have bound a main instance.");

            return widget.StateMachine.BindViewModelInstance(
                main,
                new Dictionary<string, ViewModelInstance>
                {
                    { "Colors", colors },
                    { "Labels", labels }
                });
        }

        private static void AnchorWidgetHorizontally(WidgetBehaviour widget, float minX, float maxX)
        {
            var rectTransform = widget.RectTransform;
            rectTransform.anchorMin = new Vector2(minX, 0f);
            rectTransform.anchorMax = new Vector2(maxX, 1f);
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
        }

        private static RenderTexture CropTopHalf(RenderTexture original)
        {
            int width = original.width;
            int height = original.height / 2;

            // Take the top-half rows. The read's origin is bottom-left, like ReadPixels.
            Color32[] pixels = ReadBySampling(original);
            var top = new Color32[width * height];
            System.Array.Copy(pixels, width * height, top, 0, top.Length);
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.SetPixels32(top);
            tex.Apply();

            // Blit into a new temporary RT and return it
            var tmpRT = RenderTexture.GetTemporary(width, height, 0, original.format);
            Graphics.Blit(tex, tmpRT);
            UnityEngine.Object.Destroy(tex);
            return tmpRT;
        }

        /// <summary>
        /// We test that the initial values set when the widget status is Loaded show up on the initial frame, regardless of whether the values were set in OnWidgetStatusChanged, Start, or Update.
        /// This is important because we want to ensure that the initial values are set correctly as long as the widget is loaded.
        /// </summary>
        [UnityTest]
        public IEnumerator DataBinding_InitialValues_SetWhenWidgetStatusLoaded_AreConsistent([Values] ThreadingMode mode)
        {
            // Test setting data binding values in these three different ways
            var setupMethods = new[]
            {
                ("OnWidgetStatusChanged", RewardsDataBindingTester.SetMethod.OnWidgetStatusChanged),
                ("Start", RewardsDataBindingTester.SetMethod.Start),
                ("Update", RewardsDataBindingTester.SetMethod.Update)
            };

            // Test both attaching the data binding tester to the panel and directly to the widget
            // We do this because the order of operations for methods like Update() in the panel and widget may be different, and we want to ensure that the results are consistent regardless of where the data binding tester is attached.
            var attachmentModes = new[]
            {
                RewardsDataBindingTester.AttachmentMode.ToPanel,
                RewardsDataBindingTester.AttachmentMode.ToWidget
            };

            // We're using a single golden ID for all tests since the results should be identical
            string goldenId = "DataBinding_InitialValues_SetMethods_Consistent";

            ImageComparisonSettings imageComparisonSettings = new ImageComparisonSettings
            {
                PerPixelCorrectnessThreshold = 0.1f,
                PerPixelGammaThreshold = 0.1f,
                IncorrectPixelsThreshold = 0.07f,

                ActivePixelTests = ImageComparisonSettings.PixelTests.DeltaE | ImageComparisonSettings.PixelTests.DeltaAlpha | ImageComparisonSettings.PixelTests.DeltaGamma,
                ActiveImageTests = ImageComparisonSettings.ImageTests.IncorrectPixelsCount
            };

            // Test each combination of setup method and attachment mode
            foreach (var attachmentMode in attachmentModes)
            {
                foreach (var (methodName, method) in setupMethods)
                {
                    RivePanel panel = null;
                    RewardsDataBindingTester rewardsDataBindingTester = null;

                    yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                        TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                        (prefab) =>
                        {
                            var panelObj = UnityEngine.Object.Instantiate(prefab);
                            panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                            panel.SetDimensions(new Vector2(800, 600));

                            var widget = panel.GetComponentInChildren<RiveWidget>();
                            // Destroy the default widget and add a new one
                            DestroyObj(widget);
                            widget = panelObj.AddComponent<RiveWidget>();
                            widget.transform.SetParent(panelObj.transform, false);
                            widget.ScaleFactor = 9.37f; // We just want to focus on the text for this test.
                            widget.Fit = Fit.Layout;


                            if (attachmentMode == RewardsDataBindingTester.AttachmentMode.ToPanel)
                            {
                                rewardsDataBindingTester = panelObj.AddComponent<RewardsDataBindingTester>();
                            }
                            else
                            {
                                rewardsDataBindingTester = widget.gameObject.AddComponent<RewardsDataBindingTester>();
                            }

                            rewardsDataBindingTester.SetMethodToUse(method);
                            rewardsDataBindingTester.RiveWidget = widget;
                        },
                        () => Assert.Fail($"Failed to load panel prefab")
                    );

                    Asset riveAsset = null;
                    yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                        TestAssetReferences.riv_rewards_db,
                        (asset) => riveAsset = asset,
                        () => Assert.Fail($"Failed to load Rewards asset")
                    );

                    var widget = panel.GetComponentInChildren<RiveWidget>();
                    File riveFile = File.Load(riveAsset);
                    widget.Load(riveFile);
                    widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

                    yield return rewardsDataBindingTester.IsComplete();
                    yield return WaitForChangesToLand(panel);
                    yield return new WaitForEndOfFrame();

                    // We're cropping to the top half of the image to avoid subtle animation differences in the bottom half of the image that are not relevant to the test.
                    // We want to verify that the number/text values are set correctly, not the animation state of the widget.
                    RenderTexture croppedRT = CropTopHalf(panel.RenderTexture);
                    yield return m_goldenHelper.AssertWithRenderTexture(
                      goldenId,
                      croppedRT,
                      imageComparisonSettings,
                      applyColorCorrection: false // We've already applied color correction to the render texture, so we don't need to apply it again.
                    );
                    RenderTexture.ReleaseTemporary(croppedRT);

                    DestroyObj(panel.gameObject);
                    riveFile?.Dispose();
                    yield return null;
                }
            }
        }

        [UnityTest]
        public IEnumerator RivePanel_Supports_ImageDataBinding([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;

            // Spawn the panel
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            // Load the image data binding test rive file
            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_image_db_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            // Load the test image assets
            ImageOutOfBandAsset desertImageAsset = null;
            ImageOutOfBandAsset forestImageAsset = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<ImageOutOfBandAsset>(
                TestAssetReferences.imageasset_desert,
                (asset) => desertImageAsset = asset,
                () => Assert.Fail($"Failed to load desert image asset")
            );

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<ImageOutOfBandAsset>(
                TestAssetReferences.imageasset_forest,
                (asset) => forestImageAsset = asset,
                () => Assert.Fail($"Failed to load forest image asset")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Contain;

            try
            {
                // Decode the image assets
                desertImageAsset.Load();
                forestImageAsset.Load();

                // <-- Case 1: Initial state with default/no image -->
                File file1 = File.Load(riveAsset);
                widget.Load(file1);
                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

                yield return WaitForFirstFrame(panel, widget);

                // Test initial state (should show default or no image)
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_InitialState_NoImage",
                    panel.RenderTexture
                );

                // <-- Case 2: Set desert image via data binding -->
                BoundValues.SetImage(widget, "image", desertImageAsset);
                yield return new WaitForEndOfFrame();

                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_DesertImage",
                    panel.RenderTexture
                );

                // <-- Case 3: Change to forest image -->
                BoundValues.SetImage(widget, "image", forestImageAsset);
                yield return new WaitForEndOfFrame();

                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_ForestImage",
                    panel.RenderTexture
                );

                // <-- Case 4: Set image to null -->
                BoundValues.SetImage(widget, "image", null);
                yield return new WaitForEndOfFrame();

                // It should show the initial state (no image)
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_InitialState_NoImage",
                    panel.RenderTexture
                );

                file1?.Dispose();
            }
            finally
            {
                // Clean up
                desertImageAsset?.Unload();
                forestImageAsset?.Unload();
                DestroyObj(panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RivePanel_Supports_FontDataBinding([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;

            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Asset riveAsset = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_font_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_font_databinding_test}")
            );

            FontOutOfBandAsset sekuyaRegularFont = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<FontOutOfBandAsset>(
                TestAssetReferences.fontasset_sekuya_regular,
                (asset) => sekuyaRegularFont = asset,
                () => Assert.Fail($"Failed to load font at {TestAssetReferences.fontasset_sekuya_regular}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Contain;

            Texture2D initialSnapshot = null;
            Texture2D boundSnapshot = null;

            try
            {
                sekuyaRegularFont.Load();

                using File file = File.Load(riveAsset);
                widget.Load(file);
                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

                yield return RivePanelTestUtils.WaitForLoaded(widget);
                yield return WaitForPanelRenderSettled(panel, frames: 1);

                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_FontDataBinding_InitialState",
                    panel.RenderTexture
                );
                initialSnapshot = CaptureRenderTexture(panel.RenderTexture);

                BoundValues.SetFont(widget, "font", sekuyaRegularFont);
                yield return WaitForPanelRenderSettled(panel, frames: 2);

                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_FontDataBinding_NewFont",
                    panel.RenderTexture
                );
                boundSnapshot = CaptureRenderTexture(panel.RenderTexture);

                Assert.IsFalse(
                    AreTexturesIdentical(initialSnapshot, boundSnapshot),
                    "Binding a distinct font should change the rendered output"
                );
            }
            finally
            {
                if (boundSnapshot != null) DestroyObj(boundSnapshot);
                if (initialSnapshot != null) DestroyObj(initialSnapshot);
                sekuyaRegularFont?.Unload();
                if (panel != null) DestroyObj(panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RivePanel_ImageDataBinding_InitialFrameSetup([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            // Load assets
            Asset riveAsset = null;
            ImageOutOfBandAsset desertImageAsset = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_image_db_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load rive asset")
            );

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<ImageOutOfBandAsset>(
                TestAssetReferences.imageasset_desert,
                (asset) => desertImageAsset = asset,
                () => Assert.Fail($"Failed to load desert image asset")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Contain;

            try
            {
                // Decode the image asset
                desertImageAsset.Load();

                // Set up image on initial frame using OnWidgetStatusChanged
                widget.OnWidgetStatusChanged += () =>
                {
                    if (widget.Status == WidgetStatus.Loaded)
                    {
                        BoundValues.SetImage(widget, "image", desertImageAsset);
                    }
                };

                File riveFile = File.Load(riveAsset);
                widget.Load(riveFile);
                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

                yield return WaitForFirstFrame(panel, widget);

                // Verify that setting image on initial frame works correctly
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_DesertImage",
                    panel.RenderTexture
                );

                riveFile?.Dispose();
            }
            finally
            {
                desertImageAsset?.Unload();
                DestroyObj(panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RivePanel_Supports_ArtboardDataBinding([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            // Load the artboard data binding test rive file
            Asset artboardTestAsset = null;
            string artboardTestPath = TestAssetReferences.riv_artboard_db_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                artboardTestPath,
                (asset) => artboardTestAsset = asset,
                () => Assert.Fail($"Failed to load artboard test asset at {artboardTestPath}")
            );

            // Load the external artboard rive file for cross-file testing
            Asset externalArtboardAsset = null;
            string externalArtboardAssetPath = TestAssetReferences.riv_ratingAnimationWithEvents;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                externalArtboardAssetPath,
                (asset) => externalArtboardAsset = asset,
                () => Assert.Fail($"Failed to load external artboard asset at {externalArtboardAssetPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Contain;

            try
            {
                // Load the main artboard test file
                File artboardFile = File.Load(artboardTestAsset);
                File externalArtboardFile = File.Load(externalArtboardAsset);

                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;
                widget.Load(artboardFile);

                yield return WaitForFirstFrame(panel, widget);

                // The external file as a handle too, for a BackgroundThread panel.
                FileHandle externalHandle = null;
                if (mode == ThreadingMode.BackgroundThread)
                {
                    Future<FileHandle> loading = FileHandle.LoadAsync(externalArtboardAsset);
                    yield return new WaitUntil(() => loading.IsDone);
                    externalHandle = loading.Result;
                }

                // Sets an artboard property through whichever family the panel gives.
                void SetArtboard(string property, string artboardName, bool external)
                {
                    if (mode == ThreadingMode.BackgroundThread)
                    {
                        FileHandle source = external ? externalHandle : widget.FileHandle;
                        BindableArtboardHandle bindable = artboardName == null ? null : source.GetBindableArtboard(artboardName);
                        widget.StateMachineHandle.GetViewModelInstance().GetArtboardProperty(property).SetValue(bindable);
                        return;
                    }
                    File plainSource = external ? externalArtboardFile : artboardFile;
                    BindableArtboard plainBindable = artboardName == null ? null : plainSource.BindableArtboard(artboardName);
                    Assert.IsTrue(artboardName == null || plainBindable != null, $"{artboardName} should exist");
                    var artboardProperty = widget.StateMachine.ViewModelInstance.GetProperty<ViewModelInstanceArtboardProperty>(property);
                    Assert.IsNotNull(artboardProperty, $"Artboard property '{property}' should exist");
                    artboardProperty.Value = plainBindable;
                }

                // <-- Case 1: Initial state with default artboards -->

                // Test initial state (should show default red and blue artboards)
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_InitialState",
                    panel.RenderTexture
                );

                yield return null;

                // <-- Case 2: Change artboard_1 to green artboard -->
                SetArtboard("artboard_1", "ArtboardGreen", external: false);
                yield return new WaitForEndOfFrame();

                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_GreenArtboard",
                    panel.RenderTexture
                );

                yield return null;

                // <-- Case 3: Change artboard_2 to artboard from external file -->
                SetArtboard("artboard_2", externalArtboardFile.ArtboardName(0), external: true);

                yield return new WaitForEndOfFrame();


                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_CrossFileArtboard",
                    panel.RenderTexture
                );

                // <-- Case 4: Change artboard_1 to null -->
                SetArtboard("artboard_1", null, external: false);
                yield return new WaitForEndOfFrame();
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_NullArtboard",
                    panel.RenderTexture
                );


                artboardFile?.Dispose();
                externalArtboardFile?.Dispose();
                externalHandle?.Dispose();
            }
            finally
            {
                DestroyObj(panel.gameObject);
            }
        }


        [UnityTest]
        public IEnumerator RivePanel_Supports_ArtboardDataBinding_WithCustomVMInstance([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            // Load the artboard data binding test rive file
            Asset artboardTestAsset = null;
            string artboardTestPath = TestAssetReferences.riv_artboard_db_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                artboardTestPath,
                (asset) => artboardTestAsset = asset,
                () => Assert.Fail($"Failed to load artboard test asset at {artboardTestPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Contain;

            File artboardFile = null;
            ViewModelInstance controlledInstance1 = null;
            ViewModelInstance controlledInstance2 = null;

            BindableArtboard controlledArtboard = null;

            try
            {
                artboardFile = File.Load(artboardTestAsset);

                widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;
                widget.Load(artboardFile);

                if (mode == ThreadingMode.BackgroundThread)
                {
                    yield return WaitForFirstFrame(panel, widget);
                }
                else
                {
                    yield return RivePanelTestUtils.WaitForLoaded(widget);
                }

                // Assigns ArtboardControlled with no instance (0) or custom instance 1 or 2,
                // through whichever family the panel gives.
                System.Action<int> assign;
                if (mode == ThreadingMode.BackgroundThread)
                {
                    FileHandle file = widget.FileHandle;
                    ViewModelHandle controlled = file.GetViewModel("ControlledViewModel");
                    ViewModelInstanceHandle custom1 = controlled.InstantiateBlank();
                    custom1.GetStringProperty("text").SetValue("Custom 1");
                    custom1.GetColorProperty("color").SetValue(new UnityEngine.Color(1, 0, 0, 1));
                    ViewModelInstanceHandle custom2 = controlled.InstantiateBlank();
                    custom2.GetStringProperty("text").SetValue("Custom 2");
                    custom2.GetColorProperty("color").SetValue(new UnityEngine.Color(0, 0, 1, 1));
                    var handleArtboards = new[]
                    {
                        file.GetBindableArtboard("ArtboardControlled"),
                        file.GetBindableArtboard("ArtboardControlled", custom1),
                        file.GetBindableArtboard("ArtboardControlled", custom2),
                    };
                    ArtboardPropertyHandle handleProperty = widget.StateMachineHandle.GetViewModelInstance().GetArtboardProperty("artboard_1");
                    assign = i => handleProperty.SetValue(handleArtboards[i]);
                }
                else
                {
                    var viewModelInstance = widget.StateMachine.ViewModelInstance;
                    Assert.IsNotNull(viewModelInstance, "ViewModelInstance should exist");

                    var artboardProp1 = viewModelInstance.GetProperty<ViewModelInstanceArtboardProperty>("artboard_1");
                    Assert.IsNotNull(artboardProp1, "Artboard property 'artboard_1' should exist");

                    // Create custom instances for the ControlledViewModel.
                    var controlledViewModel = artboardFile.GetViewModelByName("ControlledViewModel");
                    Assert.IsNotNull(controlledViewModel, "ControlledViewModel should exist in test file");

                    controlledInstance1 = controlledViewModel.CreateInstance();
                    Assert.IsNotNull(controlledInstance1, "Expected to create ControlledViewModel instance 1");
                    var text1 = controlledInstance1.GetStringProperty("text");
                    var color1 = controlledInstance1.GetColorProperty("color");
                    Assert.IsNotNull(text1, "Expected 'text' property on ControlledViewModel");
                    Assert.IsNotNull(color1, "Expected 'color' property on ControlledViewModel");
                    text1.Value = "Custom 1";
                    color1.Value = new UnityEngine.Color(1, 0, 0, 1); // Red

                    controlledInstance2 = controlledViewModel.CreateInstance();
                    Assert.IsNotNull(controlledInstance2, "Expected to create ControlledViewModel instance 2");
                    var text2 = controlledInstance2.GetStringProperty("text");
                    var color2 = controlledInstance2.GetColorProperty("color");
                    Assert.IsNotNull(text2, "Expected 'text' property on ControlledViewModel");
                    Assert.IsNotNull(color2, "Expected 'color' property on ControlledViewModel");
                    text2.Value = "Custom 2";
                    color2.Value = new UnityEngine.Color(0, 0, 1, 1); // Blue

                    controlledArtboard = artboardFile.BindableArtboard("ArtboardControlled");
                    var controlledArtboardWithInstance1 = artboardFile.BindableArtboard("ArtboardControlled", controlledInstance1);
                    var controlledArtboardWithInstance2 = artboardFile.BindableArtboard("ArtboardControlled", controlledInstance2);
                    Assert.IsNotNull(controlledArtboard, "ArtboardControlled should exist in file");
                    Assert.IsNotNull(controlledArtboardWithInstance1,
                        "ArtboardControlled with custom instance 1 should exist in file");
                    Assert.IsNotNull(controlledArtboardWithInstance2,
                        "ArtboardControlled with custom instance 2 should exist in file");
                    var plainArtboards = new[] { controlledArtboard, controlledArtboardWithInstance1, controlledArtboardWithInstance2 };
                    assign = i => artboardProp1.Value = plainArtboards[i];
                }

                // <-- Case 1: Assign ArtboardControlled with no custom instance (default) -->
                assign(0);
                yield return new WaitForEndOfFrame();
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_Controlled_DefaultInstance",
                    panel.RenderTexture
                );

                yield return null;

                // <-- Case 2: Assign ArtboardControlled with custom instance 1 -->
                assign(1);
                yield return new WaitForEndOfFrame();
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_Controlled_CustomInstance1",
                    panel.RenderTexture
                );

                yield return null;

                // <-- Case 3: Assign ArtboardControlled with custom instance 2 -->
                assign(2);
                yield return new WaitForEndOfFrame();
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_Controlled_CustomInstance2",
                    panel.RenderTexture
                );

                yield return null;

                // <-- Case 4: Assign ArtboardControlled with no custom instance again -->
                // Goes back to the default instance rather than keeping custom instance 2.
                assign(0);
                yield return new WaitForEndOfFrame();
                yield return WaitForChangesToLand(panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ArtboardDataBinding_Controlled_DefaultInstance",
                    panel.RenderTexture
                );

                yield return null;

                artboardFile?.Dispose();
                controlledInstance1?.Dispose();
                controlledInstance2?.Dispose();

                controlledArtboard?.Dispose();
            }
            finally
            {
                DestroyObj(panel.gameObject);
            }
        }


        [UnityTest]
        public IEnumerator DataBinding_ListProperty_InitialState_ShowsExpectedVisuals([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 800));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            // Load the test rive file with list data binding
            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_db_list_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            File riveFile = File.Load(riveAsset);
            widget.Load(riveFile);
            widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

            yield return WaitForFirstFrame(panel, widget);

            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_DataBinding_ListProperty_InitialState",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            riveFile?.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator DataBinding_ListProperty_AddItems_ShowsExpectedVisuals([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 800));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_db_list_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.BindingMode = RiveWidget.DataBindingMode.Manual;
            File riveFile = File.Load(riveAsset);

            widget.OnWidgetStatusChanged += () =>
            {
                if (widget.Status == WidgetStatus.Loaded && widget.StateMachineHandle != null)
                {
                    ListPropertyHandle list = BindBlankInstanceList(widget);
                    ViewModelHandle todo = widget.FileHandle.GetViewModel("TodoItem");
                    foreach (var itemText in new[] { "Buy groceries", "Walk the dog", "Read a book", "Call friends" })
                    {
                        list.Add(NewTodo(todo, itemText));
                    }
                }
                else if (widget.Status == WidgetStatus.Loaded)
                {
                    var viewModel = widget.Artboard.DefaultViewModel;
                    var viewModelInstance = viewModel.CreateInstance();
                    widget.StateMachine.BindViewModelInstance(viewModelInstance);
                    Assert.IsNotNull(viewModelInstance, "Expected viewModelInstance to be set");

                    var listProperty = viewModelInstance.GetListProperty("items");
                    Assert.IsNotNull(listProperty, "Expected list property to exist");

                    var itemViewModel = widget.File.GetViewModelByName("TodoItem");
                    Assert.IsNotNull(itemViewModel, "Expected TodoItem view model to exist");

                    var items = new[] { "Buy groceries", "Walk the dog", "Read a book", "Call friends" };

                    foreach (var itemText in items)
                    {
                        var newInstance = itemViewModel.CreateInstance();
                        var textProperty = newInstance.GetStringProperty("text");
                        if (textProperty != null)
                        {
                            textProperty.Value = itemText;
                        }
                        listProperty.Add(newInstance);
                    }
                }
            };

            widget.Load(riveFile);

            yield return WaitForFirstFrame(panel, widget);

            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_DataBinding_ListProperty_AddItems",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            riveFile?.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator DataBinding_ListProperty_ModifyItemProperties_ShowsExpectedVisuals([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 800));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_db_list_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.BindingMode = RiveWidget.DataBindingMode.Manual;

            File riveFile = File.Load(riveAsset);

            widget.OnWidgetStatusChanged += () =>
            {
                if (widget.Status == WidgetStatus.Loaded && widget.StateMachineHandle != null)
                {
                    ListPropertyHandle list = BindBlankInstanceList(widget);
                    list.Clear();
                    ViewModelHandle todo = widget.FileHandle.GetViewModel("TodoItem");
                    foreach (var itemText in new[] { "Task 1", "Task 2", "Task 3" })
                    {
                        ViewModelInstanceHandle item = NewTodo(todo, itemText);
                        item.GetBooleanProperty("isDone").SetValue(itemText == "Task 2");
                        list.Add(item);
                    }
                    list.GetInstanceAt(0).GetStringProperty("text").SetValue("Modified Task 1");
                }
                else if (widget.Status == WidgetStatus.Loaded)
                {
                    var viewModel = widget.Artboard.DefaultViewModel;
                    var viewModelInstance = viewModel.CreateInstance();
                    widget.StateMachine.BindViewModelInstance(viewModelInstance);

                    var listProperty = viewModelInstance.GetListProperty("items");

                    // Clear existing items if any
                    if (listProperty != null && listProperty.Count > 0)
                    {
                        for (int i = listProperty.Count - 1; i >= 0; i--)
                        {
                            var instance = listProperty.GetInstanceAt(i);
                            if (instance != null)
                            {
                                listProperty.Remove(instance);
                            }
                        }
                    }

                    var itemViewModel = widget.File.GetViewModelByName("TodoItem");

                    var items = new[] { "Task 1", "Task 2", "Task 3" };

                    foreach (var itemText in items)
                    {
                        var newInstance = itemViewModel.CreateInstance();
                        var textProperty = newInstance.GetStringProperty("text");
                        if (textProperty != null)
                        {
                            textProperty.Value = itemText;
                        }

                        var completedProperty = newInstance.GetBooleanProperty("isDone");
                        if (completedProperty != null)
                        {
                            completedProperty.Value = itemText == "Task 2"; // Mark second task as completed
                        }

                        listProperty.Add(newInstance);
                    }

                    // Modify the first item's text after adding to list
                    if (listProperty.Count > 0)
                    {
                        var firstInstance = listProperty.GetInstanceAt(0);
                        var firstTextProperty = firstInstance.GetStringProperty("text");
                        if (firstTextProperty != null)
                        {
                            firstTextProperty.Value = "Modified Task 1";
                        }
                    }
                }
            };

            widget.Load(riveFile);

            yield return WaitForFirstFrame(panel, widget);

            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_DataBinding_ListProperty_ModifyItemProperties",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            riveFile?.Dispose();
            yield return null;
        }


        [UnityTest]
        public IEnumerator DataBinding_ListProperty_RemoveAndSwapItems_ShowsExpectedVisuals([Values] ThreadingMode mode)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;

            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 800));
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}")
            );

            Asset riveAsset = null;
            string riveAssetPath = TestAssetReferences.riv_db_list_test;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {riveAssetPath}")
            );

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.BindingMode = RiveWidget.DataBindingMode.Manual;

            File riveFile = File.Load(riveAsset);

            widget.OnWidgetStatusChanged += () =>
            {
                if (widget.Status == WidgetStatus.Loaded && widget.StateMachineHandle != null)
                {
                    ListPropertyHandle list = BindBlankInstanceList(widget);
                    ViewModelHandle todo = widget.FileHandle.GetViewModel("TodoItem");
                    foreach (var itemText in new[] { "First", "Second", "Third", "Fourth", "Fifth" })
                    {
                        list.Add(NewTodo(todo, itemText));
                    }
                    // Queued in order, so the indices are the same as the plain steps.
                    list.RemoveAt(2);
                    list.Swap(0, 3);
                }
                else if (widget.Status == WidgetStatus.Loaded)
                {
                    var viewModel = widget.Artboard.DefaultViewModel;
                    var viewModelInstance = viewModel.CreateInstance();
                    widget.StateMachine.BindViewModelInstance(viewModelInstance);
                    var listProperty = viewModelInstance.GetListProperty("items");
                    var itemViewModel = widget.File.GetViewModelByName("TodoItem");

                    // Add initial items
                    var items = new[] { "First", "Second", "Third", "Fourth", "Fifth" };

                    foreach (var itemText in items)
                    {
                        var newInstance = itemViewModel.CreateInstance();
                        var textProperty = newInstance.GetStringProperty("text");
                        if (textProperty != null)
                        {
                            textProperty.Value = itemText;
                        }
                        listProperty.Add(newInstance);
                    }

                    // Remove the middle item (index 2 - "Third")
                    if (listProperty.Count > 2)
                    {
                        listProperty.RemoveAt(2);
                    }

                    // Swap first and last items (indices 0 and 3, since we removed one item)
                    if (listProperty.Count > 3)
                    {
                        listProperty.Swap(0, 3);
                    }
                }
            };

            widget.Load(riveFile);

            yield return WaitForFirstFrame(panel, widget);

            yield return m_goldenHelper.AssertWithRenderTexture(
                "RivePanel_DataBinding_ListProperty_RemoveAndSwapItems",
                panel.RenderTexture
            );

            DestroyObj(panel.gameObject);
            riveFile?.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator RiveCanvasRenderer_MatchCanvasResolution_True_RendersCrispAndAligned()
        {
            var canvasGO = new GameObject("Canvas_MatchOn");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 3.25f;

            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                TestPrefabReferences.RivePanelWithSingleWidgetAndLayout,
                (prefab) =>
                {
                    var go = UnityEngine.Object.Instantiate(prefab, canvasGO.transform, false);
                    panel = go.GetComponent<RivePanel>();
                },
                () => Assert.Fail("Failed to load panel prefab")
            );

            var canvasRenderer = panel.gameObject.AddComponent<RiveCanvasRenderer>();
            canvasRenderer.PointerInputMode = PointerInputMode.DisablePointerInput;
            canvasRenderer.MatchCanvasResolution = true;

            // Baseline: 360x780 UI units → RT should be ceil(360*3.25) x ceil(780*3.25)
            panel.SetDimensions(new Vector2(360, 780));
            yield return null;
            yield return new WaitForEndOfFrame();

            Assert.IsNotNull(panel.RenderTexture);
            var expectedW = Mathf.CeilToInt(360 * 3.25f);
            var expectedH = Mathf.CeilToInt(780 * 3.25f);
            Assert.AreEqual(expectedW, panel.RenderTexture.width);
            Assert.AreEqual(expectedH, panel.RenderTexture.height);

            // Golden check for crisp/aligned output (MatchCanvasResolution = true)
            yield return m_goldenHelper.AssertWithRenderTexture(
                "RiveCanvasRenderer_MatchCanvasResolution_True_360x780_sf3_25",
                panel.RenderTexture
            );

            // Change rect to 1080x2340 and scale to 1/3 → on-screen pixels same as 360x780.
            // With MatchCanvasResolution=true, RT should remain ~1170x2535 (no drift).
            panel.SetDimensions(new Vector2(1080, 2340));
            panel.transform.localScale = new Vector3(1f / 3f, 1f / 3f, 1f);
            yield return new WaitForEndOfFrame();

            Assert.IsNotNull(panel.RenderTexture);
            Assert.AreEqual(expectedW, panel.RenderTexture.width);
            Assert.AreEqual(expectedH, panel.RenderTexture.height);

            // Still matches the baseline golden
            yield return m_goldenHelper.AssertWithRenderTexture(
                "RiveCanvasRenderer_MatchCanvasResolution_True_360x780_sf3_25",
                panel.RenderTexture
            );

            // Toggle MatchCanvasResolution off → next frame RT falls back to logical rect (ignores canvas scale/localScale)
            canvasRenderer.MatchCanvasResolution = false;
            yield return null;
            yield return new WaitForEndOfFrame();

            Assert.IsNotNull(panel.RenderTexture);
            Assert.AreEqual(1080, panel.RenderTexture.width);
            Assert.AreEqual(2340, panel.RenderTexture.height);

            UnityEngine.Object.Destroy(canvasGO);
        }

        // -------- Color space and pipeline material testing --------

        private static string ColorSpaceSuffix()
        {
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? "Linear" : "Gamma";
        }

        private static RenderTexture MakeRT(int w = 512, int h = 512)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "GoldenCaptureRT" };
            rt.Create();
            return rt;
        }

        private IEnumerator LoadMaterialRegistryCoroutine(System.Action<Rive.Tests.Utils.MaterialRegistry> onLoaded)
        {
            const string address = "Packages/app.rive.rive-unity.tests/Shared/Assets/MaterialRegistry.asset";
            Rive.Tests.Utils.MaterialRegistry registry = null;
            bool failed = false;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Tests.Utils.MaterialRegistry>(
                address,
                asset => registry = asset,
                () => failed = true
            );
            Assert.IsFalse(failed, $"MaterialRegistry Addressable not found. Ensure Addressables includes '{address}'.");
            onLoaded?.Invoke(registry);
        }



        private IEnumerator WorldspaceMaterialGolden(Material worldspaceMat,
                                                    string goldenId,
                                                    string riveAssetPath = null,
                                                    Vector2? panelDimensions = null)
        {
            var panelPrefabPath = TestPrefabReferences.RivePanelWithSingleWidget;
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                panelPrefabPath,
                prefab =>
                {
                    var go = UnityEngine.Object.Instantiate(prefab);
                    panel = go.GetComponent<RivePanel>();
                    panel.SetDimensions(panelDimensions ?? new Vector2(512, 512));
                    // Frozen on its first frame, so the capture doesn't depend
                    // on how long the first frames took.
                    panel.GetComponentInChildren<RiveWidget>().Speed = 0f;
                },
                () => Assert.Fail($"Failed to load panel prefab at {panelPrefabPath}"));

            // If a custom rive asset was provided, load it into the panel's widget.
            if (!string.IsNullOrEmpty(riveAssetPath))
            {
                Rive.Asset riveAsset = null;
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                    riveAssetPath,
                    asset => riveAsset = asset,
                    () => Assert.Fail($"Failed to load rive asset at {riveAssetPath}")
                );

                Assert.IsNotNull(riveAsset, $"Rive asset at path {riveAssetPath} could not be loaded.");
                var widget = panel.GetComponentInChildren<RiveWidget>();
                Assert.IsNotNull(widget, "Expected RiveWidget in panel prefab.");

                widget.Load(riveAsset);
            }

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.transform.position = new Vector3(0, 0, 2.0f);
            var mr = quad.GetComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(worldspaceMat);

            var rtr = quad.AddComponent<Rive.Components.RiveTextureRenderer>();
            rtr.SetPanel(panel);

            var cam = new GameObject("WorldspaceCaptureCam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Color;
            cam.backgroundColor = UnityEngine.Color.black;
            cam.orthographic = true;
            cam.orthographicSize = 0.5f;

            cam.transform.position = new Vector3(0, 0, 0);



            // Check if there's already a directional light in the scene and use that otherwise, create a new one.
            // If we don't do this, the scene might be blown out because there are multiple lights
            var existingLight = ObjectHelper.FindAny<Light>();
            if (existingLight == null || existingLight.type != LightType.Directional)
            {
                var lightGO = new GameObject("Directional Light");
                var light = lightGO.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 0.7f;
            }

            var capture = MakeRT(512, 512);
            cam.targetTexture = capture;

            // The editor lights from the skybox, a test player with GI off
            // doesn't, so only the light above counts in both.
            AmbientMode ambientMode = RenderSettings.ambientMode;
            UnityEngine.Color ambientLight = RenderSettings.ambientLight;
            float reflectionIntensity = RenderSettings.reflectionIntensity;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = UnityEngine.Color.black;
            RenderSettings.reflectionIntensity = 0f;
            try
            {
                yield return null;
                yield return new WaitForEndOfFrame();

                yield return m_goldenHelper.AssertWithRenderTexture(goldenId, capture, applyColorCorrection: false);
            }
            finally
            {
                RenderSettings.ambientMode = ambientMode;
                RenderSettings.ambientLight = ambientLight;
                RenderSettings.reflectionIntensity = reflectionIntensity;
            }

            DestroyObj(quad);
            DestroyObj(cam.gameObject);
            DestroyObj(panel.gameObject);
            capture.Release();
            DestroyObj(capture);
        }


        [UnityTest]
        public IEnumerator Worldspace_RiveTextureRenderer_Lit_ColorSpace_Correct()
        {
            Rive.Tests.Utils.MaterialRegistry reg = null;
            yield return LoadMaterialRegistryCoroutine(r => reg = r);
            Assert.IsNotNull(reg, "MaterialRegistry not loaded.");
            var litShader = reg.GetLitShaderForCurrentRP();
            Assert.IsNotNull(litShader, "Lit shader for current pipeline not found.");
            var riveLit = new Material(litShader);

            string goldenId;
#if RIVE_USING_HDRP
            goldenId = $"Worldspace_RiveTextureRenderer_Lit_HDRP";
#elif RIVE_USING_URP
            goldenId = $"Worldspace_RiveTextureRenderer_Lit_URP_{ColorSpaceSuffix()}";
#else
            // Built in RP seems to have stronger color differences between gamma and linear, so we do two different goldens here based on color space.
            goldenId = $"Worldspace_RiveTextureRenderer_Lit_BiRP_{ColorSpaceSuffix()}";
#endif

            Assert.IsNotNull(riveLit, "Lit material not found in MaterialRegistry for current pipeline.");
            yield return WorldspaceMaterialGolden(riveLit, goldenId);
        }

        /// <summary>
        /// Ensures that the alpha channel is correctly rendered in lit worldspace materials.
        /// </summary>
        [UnityTest]
        public IEnumerator Worldspace_RiveTextureRenderer_Lit_ColorSpace_Alpha_Correct()
        {
            Rive.Tests.Utils.MaterialRegistry reg = null;
            yield return LoadMaterialRegistryCoroutine(r => reg = r);
            Assert.IsNotNull(reg, "MaterialRegistry not loaded.");
            var litShader = reg.GetLitShaderForCurrentRP();
            Assert.IsNotNull(litShader, "Lit shader for current pipeline not found.");
            var riveLit = new Material(litShader);

            string goldenId;
#if RIVE_USING_HDRP
            goldenId = $"Worldspace_RiveTextureRenderer_Lit_HDRP_Alpha";
#elif RIVE_USING_URP
            goldenId = $"Worldspace_RiveTextureRenderer_Lit_URP_Alpha";
#else
            goldenId = $"Worldspace_RiveTextureRenderer_Lit_BiRP_Alpha_{ColorSpaceSuffix()}";
#endif


            yield return WorldspaceMaterialGolden(riveLit, goldenId, TestAssetReferences.riv_cute_robot, new Vector2(512, 512));
        }

        [UnityTest]
        public IEnumerator Worldspace_RiveTextureRenderer_Unlit_ColorSpace_Correct()
        {
            Rive.Tests.Utils.MaterialRegistry reg = null;
            yield return LoadMaterialRegistryCoroutine(r => reg = r);
            Assert.IsNotNull(reg, "MaterialRegistry not loaded.");
            var unlitShader = reg.GetUnlitShaderForCurrentRP();
            Assert.IsNotNull(unlitShader, "Unlit shader for current pipeline not found.");
            var riveUnlit = new Material(unlitShader);

            string goldenId;
#if RIVE_USING_HDRP
            goldenId = $"Worldspace_RiveTextureRenderer_Unlit_HDRP";
#elif RIVE_USING_URP
            goldenId = $"Worldspace_RiveTextureRenderer_Unlit_URP";
#else
            goldenId = $"Worldspace_RiveTextureRenderer_Unlit_BiRP";
#endif

            Assert.IsNotNull(riveUnlit, "Unlit material not found in MaterialRegistry for current pipeline.");
            yield return WorldspaceMaterialGolden(riveUnlit, goldenId);
        }

        /// <summary>
        /// Ensures that the alpha channel is correctly rendered in unlit worldspace materials.
        /// </summary>
        /// <returns></returns>
        [UnityTest]
        public IEnumerator Worldspace_RiveTextureRenderer_Unlit_ColorSpace_Alpha_Correct()
        {
            Rive.Tests.Utils.MaterialRegistry reg = null;
            yield return LoadMaterialRegistryCoroutine(r => reg = r);
            Assert.IsNotNull(reg, "MaterialRegistry not loaded.");
            var unlitShader = reg.GetUnlitShaderForCurrentRP();
            Assert.IsNotNull(unlitShader, "Unlit shader for current pipeline not found.");
            var riveUnlit = new Material(unlitShader);

            string goldenId;
#if RIVE_USING_HDRP
            goldenId = $"Worldspace_RiveTextureRenderer_Unlit_HDRP_Alpha";
#elif RIVE_USING_URP
            goldenId = $"Worldspace_RiveTextureRenderer_Unlit_URP_Alpha";
#else
            goldenId = $"Worldspace_RiveTextureRenderer_Unlit_BiRP_Alpha";
#endif

            yield return WorldspaceMaterialGolden(riveUnlit, goldenId, TestAssetReferences.riv_cute_robot, new Vector2(512, 512));
        }

        /// <summary>
        /// Tests that the custom material used by RiveCanvasRenderer in a Canvas setup produces correct output across color spaces.
        /// </summary>
        /// <returns></returns>
        [UnityTest]
        public IEnumerator Canvas_DefaultMaterial_ColorSpace_Correct()
        {
            // We expect the same output across pipelines for the UI path so we don't vary by RP here.
            var canvasGO = new GameObject("Canvas_ColorSpace");
            var cam = new GameObject("UICam_ColorSpace").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Color;
            cam.backgroundColor = UnityEngine.Color.black;
            cam.orthographic = true;
            cam.transform.position = new Vector3(0, 0, -10f);

            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;

            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                TestPrefabReferences.RivePanelWithSingleWidget,
                prefab =>
                {
                    var go = UnityEngine.Object.Instantiate(prefab);
                    panel = go.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(1920, 1080));
                },
                () => Assert.Fail("Failed to load panel prefab"));


            string riveAssetPath = TestAssetReferences.riv_ratingAnimationWithEvents;

            Rive.Asset riveAsset = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                riveAssetPath,
                asset => riveAsset = asset,
                () => Assert.Fail($"Failed to load rive asset at {riveAssetPath}")
            );

            Assert.IsNotNull(riveAsset, $"Rive asset at path {riveAssetPath} could not be loaded.");
            var widget = panel.GetComponentInChildren<RiveWidget>();
            Assert.IsNotNull(widget, "Expected RiveWidget in panel prefab.");

            widget.Load(riveAsset);

            var uiRenderer = panel.gameObject.AddComponent<Rive.Components.RiveCanvasRenderer>();
            uiRenderer.PointerInputMode = Rive.Components.PointerInputMode.DisablePointerInput;
            uiRenderer.MatchCanvasResolution = false;
            uiRenderer.CustomMaterial = null;

            panel.transform.SetParent(canvasGO.transform, false);

            var capture = MakeRT(1280, 720);
            cam.targetTexture = capture;

            yield return null;
            yield return new WaitForEndOfFrame();

            var goldenId = "Canvas_CustomDefaultMaterial_WorksAcrossPipelines";
            yield return m_goldenHelper.AssertWithRenderTexture(goldenId, capture, applyColorCorrection: false);

            DestroyObj(panel.gameObject);
            DestroyObj(canvasGO);
            DestroyObj(cam.gameObject);
            capture.Release();
            DestroyObj(capture);
        }

        /// <summary>
        /// Alpha-heavy HUD golden used to catch regressions in premultiplied alpha compositing.
        /// </summary>
        [UnityTest]
        public IEnumerator Canvas_DefaultMaterial_GameHudScope_AlphaHeavy_Correct()
        {
            var canvasGO = new GameObject("Canvas_GameHudScope");
            var cam = new GameObject("UICam_GameHudScope").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Color;
            cam.backgroundColor = UnityEngine.Color.black;
            cam.orthographic = true;
            cam.transform.position = new Vector3(0, 0, -10f);

            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;

            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                TestPrefabReferences.RivePanelWithSingleWidget,
                prefab =>
                {
                    var go = UnityEngine.Object.Instantiate(prefab);
                    panel = go.GetComponent<RivePanel>();
                    panel.SetDimensions(new Vector2(1920, 1080));
                },
                () => Assert.Fail("Failed to load panel prefab"));

            Rive.Asset riveAsset = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_gameHudScope,
                asset => riveAsset = asset,
                () => Assert.Fail($"Failed to load rive asset at {TestAssetReferences.riv_gameHudScope}")
            );

            Assert.IsNotNull(riveAsset, $"Rive asset at path {TestAssetReferences.riv_gameHudScope} could not be loaded.");
            var widget = panel.GetComponentInChildren<RiveWidget>();
            Assert.IsNotNull(widget, "Expected RiveWidget in panel prefab.");

            widget.Load(riveAsset);

            var uiRenderer = panel.gameObject.AddComponent<Rive.Components.RiveCanvasRenderer>();
            uiRenderer.PointerInputMode = Rive.Components.PointerInputMode.DisablePointerInput;
            uiRenderer.MatchCanvasResolution = false;
            uiRenderer.CustomMaterial = null;

            panel.transform.SetParent(canvasGO.transform, false);

            var capture = MakeRT(1920, 1080);
            cam.targetTexture = capture;

            yield return null;
            yield return new WaitForEndOfFrame();

            const string goldenId = "Canvas_GameHudScope_AlphaHeavy_RendersCorrectly";
            yield return m_goldenHelper.AssertWithRenderTexture(goldenId, capture, applyColorCorrection: false);

            DestroyObj(panel.gameObject);
            DestroyObj(canvasGO);
            DestroyObj(cam.gameObject);
            capture.Release();
            DestroyObj(capture);
        }


#if RIVE_USING_EXPERIMENTAL
        // ----- RenderTextureImageSource golden tests -----
        // Bind a Unity RenderTexture into the image_db_test .riv's "image" property
        // via RenderTextureImageSource and golden the panel output, so orientation +
        // color are verified end-to-end through the real display path.

        // Asymmetric quadrants so a missing/extra flip is obvious
        private static Texture2D MakeQuadrantTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color32[size * size];
            int half = size / 2;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // Texture origin is bottom-left.
                    bool top = y >= half;
                    bool right = x >= half;
                    Color32 c;
                    if (top && !right) c = new Color32(255, 0, 0, 255);       // top-left  red
                    else if (top && right) c = new Color32(0, 255, 0, 255);   // top-right green
                    else if (!top && !right) c = new Color32(0, 0, 255, 255); // bottom-left blue
                    else c = new Color32(188, 188, 188, 255);                 // bottom-right ~50% gray
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return tex;
        }

        private static Texture2D MakeSolidTexture(int size, Color32 color)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var px = new Color32[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = color;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return tex;
        }

        // sRGB=true mirrors a normal color RT (gamma bytes, sampled back to linear);
        // sRGB=false mirrors a UNORM target (the VideoPlayer / custom-render case,
        // which ends up holding linear data in a Linear project).
        private static RenderTexture CreateSourceRenderTexture(Texture2D content, bool sRGB)
        {
            var rt = new RenderTexture(content.width, content.height, 0,
                RenderTextureFormat.ARGB32,
                sRGB ? RenderTextureReadWrite.sRGB : RenderTextureReadWrite.Linear);
            rt.Create();
            Graphics.Blit(content, rt);
            return rt;
        }

        // Suffix for references whose look intentionally varies by backend/color
        // space (i.e. the un-corrected None path). Auto references don't need this.
        private string CurrentBackendColorSuffix()
        {
            string orientation = SystemInfo.graphicsUVStartsAtTop ? "TopDown" : "BottomUp";
            string colorSpace = QualitySettings.activeColorSpace == ColorSpace.Linear ? "Linear" : "Gamma";
            return $"{orientation}_{colorSpace}";
        }

        private class RtImageSetup
        {
            public RivePanel Panel;
            public RiveWidget Widget;
            public ImageTarget ImageProp;
            public File File;
        }

        // Spawns the single-widget panel (800x600, Contain to match the existing
        // image-binding goldens), loads image_db_test, auto-binds, and hands back
        // the "image" property to drive. Yields the RtImageSetup as its last value.
        // The "image" property through whichever family the panel gives.
        private sealed class ImageTarget
        {
            public ViewModelInstanceImageProperty Plain;
            public ImagePropertyHandle Handle;

            public ImageOutOfBandAsset Value
            {
                set
                {
                    if (Handle != null)
                    {
                        Handle.SetValue(value);
                    }
                    else
                    {
                        Plain.Value = value;
                    }
                }
            }

            public void SetFromRenderTextureImageSource(RenderTextureImageSource image)
            {
                if (Handle != null)
                {
                    Handle.SetFromRenderTextureImageSource(image);
                }
                else
                {
                    Plain.SetFromRenderTextureImageSource(image);
                }
            }
        }

        private IEnumerator SetupImageDbPanel(ThreadingMode mode)
        {
            RivePanel panel = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<GameObject>(
                TestPrefabReferences.RivePanelWithSingleWidget,
                (prefab) =>
                {
                    var panelObj = UnityEngine.Object.Instantiate(prefab);
                    panel = panelObj.GetComponent<RivePanel>();
                    panel.ThreadingMode = mode;
                    panel.SetDimensions(new Vector2(800, 600));
                },
                () => Assert.Fail("Failed to load panel prefab"));

            Asset riveAsset = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_image_db_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_image_db_test}"));

            var widget = panel.GetComponentInChildren<RiveWidget>();
            widget.Fit = Fit.Contain;

            File file = File.Load(riveAsset);
            widget.Load(file);
            widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;
            yield return WaitForFirstFrame(panel, widget);

            var imageProp = new ImageTarget();
            if (mode == ThreadingMode.BackgroundThread)
            {
                imageProp.Handle = widget.StateMachineHandle.GetViewModelInstance().GetImageProperty("image");
            }
            else
            {
                var vmi = widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(vmi, "ViewModelInstance should exist");
                imageProp.Plain = vmi.GetProperty<ViewModelInstanceImageProperty>("image");
                Assert.IsNotNull(imageProp.Plain, "Image property should exist");
            }

            yield return new RtImageSetup { Panel = panel, Widget = widget, ImageProp = imageProp, File = file };
        }

        // The native bind only works on Metal/D3D/Vulkan; skip (don't fail) elsewhere
        // (e.g. OpenGL CI) so these goldens don't report false negatives.
        private static void IgnoreIfUnsupported(RenderTextureImageSource image)
        {
            if (!TextureHelper.SupportsRenderTextureImageSource())
            {
                Assert.Ignore($"{nameof(RenderTextureImageSource)} is not supported/ready on this backend ({SystemInfo.graphicsDeviceType}); skipping golden.");
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_Auto_RendersUprightAndColorCorrect([Values] ThreadingMode mode)
        {
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D content = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(content, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return null;// We might have missed the current frame Tick, so yield a frame to ensure it is processed on the next frame

                IgnoreIfUnsupported(image);

                // Single reference: Auto should look upright + color-correct on any
                // backend / color space.
                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_Quadrants",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(content);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_Auto_LinearSourceMatchesSRGBSource([Values] ThreadingMode mode)
        {
            // A UNORM source (the VideoPlayer / custom-render layout) should look
            // identical under Auto to the sRGB source, so it's asserted against the
            // same RenderTextureImage_Auto_Quadrants reference.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D content = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(content, sRGB: false);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return null;

                IgnoreIfUnsupported(image);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_Quadrants",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(content);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        // We use a flat 50% gray as the gamma-sensitive test case: a burned (double-color-corrected)
        // result makes it much darker, which the comparison catches.
        [UnityTest]
        public IEnumerator RenderTextureImage_Auto_MidGray_IsNotDoubleColorCorrected([Values] ThreadingMode mode)
        {

            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D content = MakeSolidTexture(256, new Color32(188, 188, 188, 255));
            RenderTexture sourceRT = CreateSourceRenderTexture(content, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return null;

                IgnoreIfUnsupported(image);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_MidGray",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(content);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_None_BindsUnprocessed([Values] ThreadingMode mode)
        {
            // None binds the source as-is, so the look intentionally varies by
            // backend (flip) and color space (decode). The reference is therefore
            // suffixed per config; capture one per backend/color space you ship.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D content = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(content, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.None,
                    RenderTextureImageSource.RefreshMode.Manual);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return null;

                IgnoreIfUnsupported(image);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    $"RenderTextureImage_None_Unprocessed_{CurrentBackendColorSuffix()}",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(content);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_ManualRefresh_ReflectsSourceChange([Values] ThreadingMode mode)
        {
            // Manual mode: changing the image source and calling Refresh() should update
            // the display, because each Refresh() returns a new native pointer which re-pushes and dirties the property.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;


            Texture2D quadrants = MakeQuadrantTexture(256);
            Texture2D gray = MakeSolidTexture(256, new Color32(188, 188, 188, 255));
            RenderTexture sourceRT = CreateSourceRenderTexture(quadrants, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return null;


                IgnoreIfUnsupported(image);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_Quadrants",
                    s.Panel.RenderTexture);

                // Change the source contents in place, then ask for a refresh.
                Graphics.Blit(gray, sourceRT);
                image.Refresh();

                // Wait a few frames to make sure the refresh is processed.   
                for (int i = 0; i < 3; i++) yield return null;

                yield return new WaitForEndOfFrame();


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_MidGray",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(quadrants);
                DestroyObj(gray);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_PerFrame_AutoReflectsSourceChange([Values] ThreadingMode mode)
        {
            // PerFrame mode (the default): no explicit Refresh()
            // is needed. The manager ticks the image every frame, which re-blits
            // and re-pushes a new pointer, so an image change shows up automatically.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D quadrants = MakeQuadrantTexture(256);
            Texture2D gray = MakeSolidTexture(256, new Color32(188, 188, 188, 255));
            RenderTexture sourceRT = CreateSourceRenderTexture(quadrants, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.PerFrame);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return null;

                IgnoreIfUnsupported(image);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_Quadrants",
                    s.Panel.RenderTexture);

                // No Refresh() call: just change the source and let the per-frame
                // tick pick it up.
                Graphics.Blit(gray, sourceRT);
                for (int i = 0; i < 3; i++) yield return null;

                yield return new WaitForEndOfFrame();


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_MidGray",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(quadrants);
                DestroyObj(gray);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_Unbind_RevertsToNoImage([Values] ThreadingMode mode)
        {
            // Clearing the render-texture binding should fall back to the .riv's
            // no-image state, reusing the existing image-binding reference.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D content = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(content, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return new WaitForEndOfFrame();

                IgnoreIfUnsupported(image);

                s.ImageProp.SetFromRenderTextureImageSource(null);
                yield return new WaitForEndOfFrame();


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_InitialState_NoImage",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(content);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_SourceDestroyed_ClearsAndShowsNoLeftovers([Values] ThreadingMode mode)
        {
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D content = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(content, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.PerFrame);
                s.ImageProp.SetFromRenderTextureImageSource(image);
                yield return null;

                IgnoreIfUnsupported(image);

                // Verify the quadrant is actually showing before we destroy the source.
                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_Quadrants",
                    s.Panel.RenderTexture);

                // Destroy the source, the intermediate should be released and the
                // panel should fall back to the no-image state and not show stale content.
                sourceRT.Release();
                UnityEngine.Object.Destroy(sourceRT);
                sourceRT = null;


                for (int i = 0; i < 3; i++)
                {
                    yield return null;
                }
                yield return null;

                Assert.IsFalse(image.IsValid);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_InitialState_NoImage",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(content);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_ReassignedSameFrame_ShowsLastSource([Values] ThreadingMode mode)
        {
            // Bind one source then a different one before any tick runs. The first
            // binding is dropped immediately, so only the second source should ever
            // build and show; the first must never appear.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D firstContent = MakeSolidTexture(256, new Color32(188, 188, 188, 255));
            Texture2D secondContent = MakeQuadrantTexture(256);
            RenderTexture firstRT = CreateSourceRenderTexture(firstContent, sRGB: true);
            RenderTexture secondRT = CreateSourceRenderTexture(secondContent, sRGB: true);
            RenderTextureImageSource firstImage = null;
            RenderTextureImageSource secondImage = null;
            try
            {
                firstImage = new RenderTextureImageSource(
                    firstRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);
                secondImage = new RenderTextureImageSource(
                    secondRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);

                // Both assignments happen in the same frame, before any tick.
                s.ImageProp.SetFromRenderTextureImageSource(firstImage);
                s.ImageProp.SetFromRenderTextureImageSource(secondImage);
                yield return null;

                IgnoreIfUnsupported(secondImage);

                // The last-assigned (quadrant) source should be what's showing.
                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_Quadrants",
                    s.Panel.RenderTexture);
            }
            finally
            {
                firstImage?.Dispose();
                secondImage?.Dispose();
                if (firstRT != null) { firstRT.Release(); DestroyObj(firstRT); }
                if (secondRT != null) { secondRT.Release(); DestroyObj(secondRT); }
                DestroyObj(firstContent);
                DestroyObj(secondContent);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_ReassignedSameFrameToImageAsset_ShowsImageAsset([Values] ThreadingMode mode)
        {
            // Bind a render texture then a regular image asset before any tick runs.
            // The asset assignment should unbind the render-texture source so it
            // cannot overwrite the asset on the next manager tick.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D renderTextureContent = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(renderTextureContent, sRGB: true);
            RenderTextureImageSource renderTextureImage = null;
            ImageOutOfBandAsset imageAsset = null;
            try
            {
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<ImageOutOfBandAsset>(
                    TestAssetReferences.imageasset_desert,
                    (asset) => imageAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {TestAssetReferences.imageasset_desert}"));
                imageAsset.Load();

                renderTextureImage = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);

                // Both assignments happen in the same frame, before any tick.
                s.ImageProp.SetFromRenderTextureImageSource(renderTextureImage);
                s.ImageProp.Value = imageAsset;
                yield return null;


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_DesertImage",
                    s.Panel.RenderTexture);
            }
            finally
            {
                renderTextureImage?.Dispose();
                imageAsset?.Unload();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(renderTextureContent);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_ReassignedToImageAssetAfterBuild_ShowsImageAsset([Values] ThreadingMode mode)
        {
            // After a real build is in flight, reassign to a regular image asset
            // in the same frame. The asset should win, not the stale render texture.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D renderTextureContent = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(renderTextureContent, sRGB: true);
            RenderTextureImageSource renderTextureImage = null;
            ImageOutOfBandAsset imageAsset = null;
            try
            {
                yield return m_testAssetLoadingManager.LoadAssetCoroutine<ImageOutOfBandAsset>(
                    TestAssetReferences.imageasset_desert,
                    (asset) => imageAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {TestAssetReferences.imageasset_desert}"));
                imageAsset.Load();

                renderTextureImage = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.PerFrame);

                // Let the render texture build and show first.
                s.ImageProp.SetFromRenderTextureImageSource(renderTextureImage);
                yield return null;

                IgnoreIfUnsupported(renderTextureImage);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RenderTextureImage_Auto_Quadrants",
                    s.Panel.RenderTexture);

                // Queue another build, then swap to the asset before the render thread drains.
                RenderTextureImageManager.Instance.Tick();
                s.ImageProp.Value = imageAsset;
                yield return null;


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_DesertImage",
                    s.Panel.RenderTexture);
            }
            finally
            {
                renderTextureImage?.Dispose();
                imageAsset?.Unload();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(renderTextureContent);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator RenderTextureImage_AssignedAndClearedSameFrame_ShowsNoImage([Values] ThreadingMode mode)
        {
            // Bind a source then clear it before any tick runs. Nothing should ever
            // build, so the panel stays in the .riv's no-image state.
            var setup = SetupImageDbPanel(mode);
            yield return setup;
            var s = setup.Current as RtImageSetup;

            Texture2D content = MakeQuadrantTexture(256);
            RenderTexture sourceRT = CreateSourceRenderTexture(content, sRGB: true);
            RenderTextureImageSource image = null;
            try
            {
                image = new RenderTextureImageSource(
                    sourceRT,
                    RenderTextureImageSource.TextureProcessingMode.Auto,
                    RenderTextureImageSource.RefreshMode.Manual);

                // Assign and clear in the same frame, before any tick.
                s.ImageProp.SetFromRenderTextureImageSource(image);
                s.ImageProp.SetFromRenderTextureImageSource(null);
                yield return null;

                IgnoreIfUnsupported(image);


                yield return WaitForChangesToLand(s.Panel);
                yield return m_goldenHelper.AssertWithRenderTexture(
                    "RivePanel_ImageDataBinding_InitialState_NoImage",
                    s.Panel.RenderTexture);
            }
            finally
            {
                image?.Dispose();
                if (sourceRT != null) { sourceRT.Release(); DestroyObj(sourceRT); }
                DestroyObj(content);
                s?.File?.Dispose();
                if (s?.Panel != null) DestroyObj(s.Panel.gameObject);
            }
        }
#endif // RIVE_USING_EXPERIMENTAL

#if RIVE_USING_EXPERIMENTAL
        /// <summary>
        /// A sheet of hairlines, caps, joins, thin fills and curves made to show how strokes
        /// antialias, captured with inkbleed off and then on. Each has its own reference,
        /// and on is only checked where inkbleed is supported.
        /// </summary>
        // Inkbleed's whole effect on the fixture measures about 0.0054 with ImageAssert's
        // metric, under the usual 0.0154, while backends differ by about 0.0008 with it off.
        private static readonly ImageComparisonSettings s_inkbleedFixtureComparison =
            new ImageComparisonSettings { AverageCorrectnessThreshold = 0.0025f };

        [UnityTest]
        public IEnumerator Inkbleed_Fixture_MatchesGoldens([Values] ThreadingMode mode)
        {
            Rive.Asset fixture = null;
            yield return m_testAssetLoadingManager.LoadAssetCoroutine<Rive.Asset>(
                TestAssetReferences.riv_inkbleedFixture,
                a => fixture = a,
                () => Assert.Fail("Failed to load the inkbleed fixture"));

            RivePanel panel = RivePanelTestUtils.CreatePanel("InkbleedFixturePanel");
            panel.ThreadingMode = mode;
            // The size it was authored at, so stroke widths and pixel phases stay as drawn.
            panel.SetDimensions(new Vector2(512, 512));
            RiveWidget widget = RivePanelTestUtils.CreateWidget<RiveWidget>();
            widget.transform.SetParent(panel.WidgetContainer, false);
            RivePanelTestUtils.MakeWidgetFillPanel(widget);
            widget.Speed = 0f;
            widget.Load(fixture);
            yield return RivePanelTestUtils.WaitForLoaded(widget);
            yield return WaitForPanelRenderSettled(panel, frames: 2);
            if (mode == ThreadingMode.BackgroundThread)
            {
                yield return WaitForFirstFrame(panel, new[] { widget });
                yield return WaitForChangesToLand(panel);
                yield return WaitForPanelRenderSettled(panel, frames: 1);
            }
            yield return m_goldenHelper.AssertWithRenderTexture(
                "Inkbleed_Fixture_Off", panel.RenderTexture, s_inkbleedFixtureComparison);

            if (!TextureHelper.SupportsInkbleed())
            {
                Assert.Ignore($"{SystemInfo.graphicsDeviceType} doesn't support inkbleed, so only off was checked.");
            }
            panel.AntialiasingMode = AntialiasingMode.Inkbleed;
            yield return WaitForPanelRenderSettled(panel, frames: 2);
            if (mode == ThreadingMode.BackgroundThread)
            {
                yield return WaitForChangesToLand(panel);
                yield return WaitForPanelRenderSettled(panel, frames: 1);
            }
            yield return m_goldenHelper.AssertWithRenderTexture(
                "Inkbleed_Fixture_On", panel.RenderTexture, s_inkbleedFixtureComparison);
        }
#endif

        private void DestroyObj(UnityEngine.Object obj)
        {
            if (obj != null)
            {
                UnityEngine.Object.Destroy(obj);
            }
        }
    }

    /// <summary>
    /// Data binding calls through whichever API the widget's panel gives, so a golden runs the same
    /// steps in both threading modes, plain objects in a MainThread panel and handles in a Background one.
    /// </summary>
    internal static class BoundValues
    {
        private static ViewModelInstanceHandle Handle(RiveWidget widget) => widget.StateMachineHandle?.GetViewModelInstance();

        private static ViewModelInstance Plain(RiveWidget widget) => widget.StateMachine.ViewModelInstance;

        internal static void SetString(RiveWidget widget, string path, string value)
        {
            if (Handle(widget) is ViewModelInstanceHandle handle) handle.GetStringProperty(path).SetValue(value);
            else Plain(widget).GetStringProperty(path).Value = value;
        }

        internal static void SetNumber(RiveWidget widget, string path, float value)
        {
            if (Handle(widget) is ViewModelInstanceHandle handle) handle.GetNumberProperty(path).SetValue(value);
            else Plain(widget).GetNumberProperty(path).Value = value;
        }

        internal static void SetBoolean(RiveWidget widget, string path, bool value)
        {
            if (Handle(widget) is ViewModelInstanceHandle handle) handle.GetBooleanProperty(path).SetValue(value);
            else Plain(widget).GetBooleanProperty(path).Value = value;
        }

        internal static void SetColor(RiveWidget widget, string path, UnityEngine.Color value)
        {
            if (Handle(widget) is ViewModelInstanceHandle handle) handle.GetColorProperty(path).SetValue(value);
            else Plain(widget).GetColorProperty(path).Value = value;
        }

        internal static void SetEnum(RiveWidget widget, string path, string value)
        {
            if (Handle(widget) is ViewModelInstanceHandle handle) handle.GetEnumProperty(path).SetValue(value);
            else Plain(widget).GetEnumProperty(path).Value = value;
        }

        /// The plain property needs the asset loaded first; the handle doesn't.
        internal static void SetImage(RiveWidget widget, string path, ImageOutOfBandAsset value)
        {
            if (Handle(widget) is ViewModelInstanceHandle handle) handle.GetImageProperty(path).SetValue(value);
            else Plain(widget).GetProperty<ViewModelInstanceImageProperty>(path).Value = value;
        }

        internal static void SetFont(RiveWidget widget, string path, FontOutOfBandAsset value)
        {
            if (Handle(widget) is ViewModelInstanceHandle handle) handle.GetFontProperty(path).SetValue(value);
            else Plain(widget).GetFontProperty(path).Value = value;
        }
    }

    /// <summary>
    /// Custom component to test setting rewards values in Start, Update, or OnWidgetStatusChanged.
    /// This component is added to the panel prefab and is used to set the rewards values in the Rive widget.
    /// </summary>
    public class RewardsDataBindingTester : MonoBehaviour
    {
        /// <summary>
        /// Enum to determine which method to use for setting the rewards values.
        /// </summary>
        public enum SetMethod
        {
            OnWidgetStatusChanged,
            Start,
            Update
        }

        /// <summary>
        /// Enum to determine where the RewardsDataBindingTester is attached.
        /// </summary>
        public enum AttachmentMode
        {
            ToPanel,
            ToWidget
        }

        [SerializeField] private RiveWidget m_riveWidget;
        private SetMethod m_methodToUse = SetMethod.OnWidgetStatusChanged;

        public RiveWidget RiveWidget
        {
            get => m_riveWidget;
            set
            {
                if (m_riveWidget != null)
                {
                    m_riveWidget.OnWidgetStatusChanged -= HandleWidgetStatusChanged;
                }
                m_riveWidget = value;

                if (m_methodToUse == SetMethod.OnWidgetStatusChanged)
                {
                    m_riveWidget.OnWidgetStatusChanged += HandleWidgetStatusChanged;
                }
            }
        }

        public void SetMethodToUse(SetMethod method)
        {
            m_methodToUse = method;
        }

        private void OnEnable()
        {

            if (m_methodToUse == SetMethod.OnWidgetStatusChanged && m_riveWidget != null)
            {
                m_riveWidget.OnWidgetStatusChanged += HandleWidgetStatusChanged;
            }
        }

        private void OnDisable()
        {
            if (m_methodToUse == SetMethod.OnWidgetStatusChanged)
            {
                m_riveWidget.OnWidgetStatusChanged -= HandleWidgetStatusChanged;
            }
        }

        private void HandleWidgetStatusChanged()
        {
            if (m_riveWidget.Status == WidgetStatus.Loaded && m_methodToUse == SetMethod.OnWidgetStatusChanged)
            {
                SetRewardsValues();
            }
        }

        private IEnumerator Start()
        {
            if (m_methodToUse == SetMethod.Start)
            {
                if (m_riveWidget.Status == WidgetStatus.Loaded)
                {
                    SetRewardsValues();

                }
                else
                {
                    // We need to wait until the widget is loaded
                    yield return RivePanelTestUtils.WaitForLoaded(m_riveWidget);
                    SetRewardsValues();
                }
            }

        }

        private bool m_hasSetValues = false;

        private void Update()
        {
            if (m_methodToUse == SetMethod.Update && !m_hasSetValues)
            {
                if (m_riveWidget.Status == WidgetStatus.Loaded)
                {
                    SetRewardsValues();
                }
            }
        }

        public IEnumerator IsComplete()
        {
            float timeout = 5.0f;
            float startTime = Time.time;

            while (!m_hasSetValues && Time.time - startTime < timeout)
            {
                yield return null;
            }

            if (!m_hasSetValues)
            {
                DebugLogger.Instance.LogWarning($"Timed out waiting for rewards values to be set using method {m_methodToUse}");
            }

            // To account for the fact that this update might be called after the panel has ticked/advanced the widget, so the values wouldn't show up until the next frame.
            if (m_methodToUse == SetMethod.Update)
            {
                yield return null;
            }
        }

        private void SetRewardsValues()
        {

            if (m_riveWidget.StateMachineHandle != null)
            {
                BoundValues.SetNumber(m_riveWidget, "Coin/Item_Value", 250);
                BoundValues.SetNumber(m_riveWidget, "Gem/Item_Value", 50);
                BoundValues.SetEnum(m_riveWidget, "Coin/Property_Of_Item/Item_Selection", "Gem");
                m_hasSetValues = true;
                return;
            }

            var viewModelInstance = m_riveWidget.StateMachine.ViewModelInstance;
            if (viewModelInstance == null)
            {
                Debug.LogError("ViewModelInstance is null. Cannot set rewards values.");
                return;
            }

            var coinProp = viewModelInstance.GetNumberProperty("Coin/Item_Value");
            if (coinProp != null) coinProp.Value = 250;

            var gemProp = viewModelInstance.GetNumberProperty("Gem/Item_Value");
            if (gemProp != null) gemProp.Value = 50;

            // We force the icon change so that our image comparison works better
            var itemProp = viewModelInstance.GetEnumProperty("Coin/Property_Of_Item/Item_Selection");
            if (itemProp != null) itemProp.Value = "Gem";

            m_hasSetValues = true;

        }
    }

}



#endif