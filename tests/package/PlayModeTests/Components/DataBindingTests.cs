using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using Rive.Components;
using Rive.Producer;
using Rive.Tests.Utils;
using Rive.Utils;
using UnityEngine;
using UnityEngine.TestTools;
using static Rive.Tests.DataBindingTests.DataBindingTestAsset;
using static Rive.Tests.DataBindingTests.DataBindingTestAsset.ViewModelInfo;
using Object = UnityEngine.Object;
using Rive.Host;

namespace Rive.Tests
{
    public class DataBindingTests
    {
        private GameObject m_widgetObject;
        private RiveWidget m_widget;
        private MockLogger mockLogger;
        private TestAssetLoadingManager testAssetLoadingManager;
        private RivePanel m_panel;
        private List<File> m_loadedFiles;

        public class DataBindingTestAsset
        {


            /// <summary>
            /// Represents an enum type definition in a view model
            /// </summary>
            public class EnumTypeDefinition
            {
                public string TypeId { get; set; }
                public string[] Values { get; set; }
            }

            /// <summary>
            /// Represents an enum property definition in a view model
            /// </summary>
            public class EnumPropertyDefinition
            {
                public string PropertyName { get; set; }
                public string EnumTypeId { get; set; }

                public string ViewModelName { get; set; }
            }

            public class PropertyInfoToSet
            {
                public object ValueToSet { get; set; }

                public Type PropertyType { get; set; }
            }

            public class ViewModelInfo
            {
                public class PropertyInfo
                {
                    public string Name { get; private set; }
                    public ViewModelDataType Type { get; private set; }

                    public PropertyInfo(string name, ViewModelDataType type)
                    {
                        Name = name;
                        Type = type;
                    }

                    public virtual void Validate(ViewModelInstance vmInstance, string addressableAssetPath)
                    {
                        ViewModelInstancePrimitiveProperty prop = null;

                        switch (Type)
                        {
                            case ViewModelDataType.String:
                                prop = vmInstance.GetProperty<ViewModelInstanceStringProperty>(Name);
                                break;
                            case ViewModelDataType.Number:
                                prop = vmInstance.GetProperty<ViewModelInstanceNumberProperty>(Name);
                                break;
                            case ViewModelDataType.Boolean:
                                prop = vmInstance.GetProperty<ViewModelInstanceBooleanProperty>(Name);
                                break;
                            case ViewModelDataType.Color:
                                prop = vmInstance.GetProperty<ViewModelInstanceColorProperty>(Name);
                                break;
                            case ViewModelDataType.Enum:
                                prop = vmInstance.GetProperty<ViewModelInstanceEnumProperty>(Name);
                                break;
                            case ViewModelDataType.Trigger:
                                prop = vmInstance.GetProperty<ViewModelInstanceTriggerProperty>(Name);
                                break;
                            case ViewModelDataType.ViewModel:
                                ViewModelInstance nestedVmInstance = vmInstance.GetProperty<ViewModelInstance>(Name);
                                Assert.IsNotNull(nestedVmInstance, $"Nested view model '{Name}' should exist in {addressableAssetPath}");
                                return;
                            default:

                                break;

                        }

                        Assert.IsNotNull(prop, $"Property '{Name}' should exist in {addressableAssetPath}");
                    }
                }



                public string Name { get; private set; }
                public string[] InstanceNames { get; private set; }

                public List<PropertyInfo> Properties { get; private set; }


                public ViewModelInfo(string name, string[] instanceNames, List<PropertyInfo> properties)
                {
                    Name = name;
                    InstanceNames = instanceNames;
                    Properties = properties;
                }

            }

            public string addressableAssetPath;
            public string defaultArtboardName;
            public string defaultStateMachineName;

            public string defaultArtboardViewModelName;

            // Expected properties in the view model

            public EnumPropertyDefinition[] expectedEnumProperties;


            public ViewModelInfo[] expectedViewModelsInFile;



            public EnumTypeDefinition[] enumTypesInFile;

            // Test values to set and verify
            public Dictionary<string, PropertyInfoToSet> testPropertyValuesToSet;

            public ViewModelInfo GetDefaultArtboardViewModelInfo()
            {
                return expectedViewModelsInFile.FirstOrDefault(vm => vm.Name == defaultArtboardViewModelName);
            }
        }

        protected virtual DataBindingTestAsset[] GetTestAssetInfo()
        {
            return new DataBindingTestAsset[]
            {
                new DataBindingTestAsset
                {
                    addressableAssetPath = TestAssetReferences.riv_asset_databinding_test,
                    defaultArtboardName = "Artboard",
                    defaultStateMachineName = "State Machine 1",
                    defaultArtboardViewModelName = "PersonViewModel",


                    expectedEnumProperties = new[]
                {
                    new DataBindingTestAsset.EnumPropertyDefinition
                    {
                        PropertyName = "country",
                        EnumTypeId = "Country",
                        ViewModelName = "PersonViewModel"
                    },
                    new DataBindingTestAsset.EnumPropertyDefinition
                    {
                        PropertyName = "favDrink/type",
                        EnumTypeId = "DrinkType",
                        ViewModelName = "DrinkViewModel"
                    }
                },
                    enumTypesInFile = new[]
                {
                    new DataBindingTestAsset.EnumTypeDefinition
                    {
                        TypeId = "Country",
                        Values = new[] { "japan", "usa", "canada" }
                    },
                    new DataBindingTestAsset.EnumTypeDefinition
                    {
                        TypeId = "DrinkType",
                        Values = new[] { "Tea", "Coffee" }
                    }
                },

                    testPropertyValuesToSet = new Dictionary<string, DataBindingTestAsset.PropertyInfoToSet>
                    {
                        {
                            "name",
                            new DataBindingTestAsset.PropertyInfoToSet
                            {
                                ValueToSet = "Test User",
                                PropertyType = typeof(ViewModelInstanceStringProperty)
                            }
                        },
                        {
                            "age",
                            new DataBindingTestAsset.PropertyInfoToSet
                            {
                                ValueToSet = 42f,
                                PropertyType = typeof(ViewModelInstanceNumberProperty)
                            }
                        },
                        {
                            "agreedToTerms",
                            new DataBindingTestAsset.PropertyInfoToSet
                            {
                                ValueToSet = true,
                                PropertyType = typeof(ViewModelInstanceBooleanProperty)
                            }
                        },
                        {
                            "favColor",
                            new DataBindingTestAsset.PropertyInfoToSet
                            {
                                ValueToSet = new Color32(255, 0, 128, 255),
                                PropertyType = typeof(ViewModelInstanceColorProperty)
                            }
                        },
                        {
                            "country",
                            new DataBindingTestAsset.PropertyInfoToSet
                            {
                                ValueToSet = "japan",
                                PropertyType = typeof(ViewModelInstanceEnumProperty)
                            }
                        },
                        {
                            "favDrink/type",
                            new DataBindingTestAsset.PropertyInfoToSet
                            {
                                ValueToSet = "Coffee",
                                PropertyType = typeof(ViewModelInstanceEnumProperty)
                            }
                        }
                    },
                    expectedViewModelsInFile = new[]
                    {
                        new DataBindingTestAsset.ViewModelInfo(name: "PersonViewModel", instanceNames: new[] { "Steve", "Jane" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("name", ViewModelDataType.String),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("age", ViewModelDataType.Number),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("agreedToTerms", ViewModelDataType.Boolean),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("favColor", ViewModelDataType.Color),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("country", ViewModelDataType.Enum),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("onFormReset", ViewModelDataType.Trigger),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("onFormSubmit", ViewModelDataType.Trigger),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("favDrink", ViewModelDataType.ViewModel)
                            }),
                        new DataBindingTestAsset.ViewModelInfo(name: "DrinkViewModel", instanceNames: new[] { "London Fog" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("type", ViewModelDataType.Enum),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("name", ViewModelDataType.String)
                            })


                    }
                },
                new DataBindingTestAsset
                {
                    addressableAssetPath = TestAssetReferences.riv_duelist_db,
                    defaultArtboardName = "Main menu",
                    defaultStateMachineName = "State Machine 1",
                    defaultArtboardViewModelName = "Main Menu",


                    expectedEnumProperties = new[]
                {
                    new DataBindingTestAsset.EnumPropertyDefinition
                    {
                        PropertyName = "SectionId",
                        EnumTypeId = "Section",
                        ViewModelName = "MenuButton"
                    },
                    new DataBindingTestAsset.EnumPropertyDefinition
                    {
                        PropertyName = "expandedSection",
                        EnumTypeId = "Section",
                        ViewModelName = "Navigation"
                    },
                    new DataBindingTestAsset.EnumPropertyDefinition
                    {
                        PropertyName = "selectedSubSection",
                        EnumTypeId = "Section",
                        ViewModelName = "Main Menu"
                    },
                    new DataBindingTestAsset.EnumPropertyDefinition
                    {
                        PropertyName = "ActiveItem",
                        EnumTypeId = "SubButtonItem",
                        ViewModelName = "SubButtonC-Item"
                    }
                },
                    enumTypesInFile = new[]
                {
                    new DataBindingTestAsset.EnumTypeDefinition
                    {
                        TypeId = "Section",
                        Values = new[] { "None", "Play", "Options", "Quit" }
                    },
                    new DataBindingTestAsset.EnumTypeDefinition
                    {
                        TypeId = "SubButtonItem",
                        Values = new[] { "Item-1", "Item-2" }
                    }
                },

                    testPropertyValuesToSet = new Dictionary<string, DataBindingTestAsset.PropertyInfoToSet>
                    {

                    },
                    expectedViewModelsInFile = new[]
                    {
                        new DataBindingTestAsset.ViewModelInfo(name: "Button", instanceNames: new[] { "Button-Play", "Button-Quit", "Button-Options" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Color property", ViewModelDataType.Color),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Label", ViewModelDataType.String),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("IsHovered", ViewModelDataType.Boolean),
                            }),
                        new DataBindingTestAsset.ViewModelInfo(name: "MenuButton", instanceNames: new[] { "MenuButton-Play", "MenuButton-Options", "MenuButton-Quit" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("SubButton-Options", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("SectionId", ViewModelDataType.Enum),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("SubButton2", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("SubButton1", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("button", ViewModelDataType.ViewModel)

                            }),
                        new DataBindingTestAsset.ViewModelInfo(name: "Navigation", instanceNames: new[] { "Navigation-Instance" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Options", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Quit", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Play", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("expandedSection", ViewModelDataType.Enum),

                            }),
                        new DataBindingTestAsset.ViewModelInfo(name: "Main Menu", instanceNames: new[] { "MainInstance" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("height", ViewModelDataType.Number),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("With", ViewModelDataType.Number),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Navigation", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("selectedSubSection", ViewModelDataType.Enum),

                            })  ,
                        new DataBindingTestAsset.ViewModelInfo(name: "SubButtonA", instanceNames: new[] { "ContinueGame", "Yes", "No", "NewGame", "Empty" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Subutton expand", ViewModelDataType.Boolean),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Label", ViewModelDataType.String)

                            }),
                         new DataBindingTestAsset.ViewModelInfo(name: "SubButtonB", instanceNames: new[] { "Music", "Empty", "Fx" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Names", ViewModelDataType.String),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Slider", ViewModelDataType.Number)

                            }),
                          new DataBindingTestAsset.ViewModelInfo(name: "SubButtonC-Item", instanceNames: new[] { "FramePsec", "Languages", "Resolution" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("ActiveItem", ViewModelDataType.Enum),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Item-2", ViewModelDataType.String),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Item-1", ViewModelDataType.String)

                            }),
                           new DataBindingTestAsset.ViewModelInfo(name: "SubButtonC", instanceNames: new[] { "Resolution", "Languages", "Empty", "FrameRate" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Label", ViewModelDataType.String),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Items", ViewModelDataType.ViewModel),

                            }),
                            new DataBindingTestAsset.ViewModelInfo(name: "SubButtons-Options", instanceNames: new[] { "SubButtons-Opts-Instance", "Empty-SubButtons-Opts" },
                            properties: new List<DataBindingTestAsset.ViewModelInfo.PropertyInfo>
                            {
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Languages", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("FrameRate", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Resolution", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("Music", ViewModelDataType.ViewModel),
                                new DataBindingTestAsset.ViewModelInfo.PropertyInfo("FX", ViewModelDataType.ViewModel),

                            })
                    }
                }

            };
        }


        [SetUp]
        public void Setup()
        {
            mockLogger = new MockLogger();
            DebugLogger.Instance = mockLogger;

            testAssetLoadingManager = new TestAssetLoadingManager();

            m_loadedFiles = new List<File>();

            m_widgetObject = new GameObject("RiveWidget");
            m_widget = m_widgetObject.AddComponent<RiveWidget>();

            var panelObject = new GameObject("RivePanel");
            m_panel = panelObject.AddComponent<RivePanel>();
            m_widget.transform.SetParent(m_panel.WidgetContainer, false);

        }

        [TearDown]
        public void TearDown()
        {
            foreach (var file in m_loadedFiles)
            {
                file.Dispose();
            }
            m_loadedFiles.Clear();

            if (m_widgetObject != null)
            {
                Object.Destroy(m_widgetObject);
            }

            if (m_panel != null)
            {
                Object.Destroy(m_panel.gameObject);
            }

            testAssetLoadingManager.UnloadAllAssets();

        }

        private File LoadAndTrackFile(Asset asset)
        {
            var file = File.Load(asset);
            m_loadedFiles.Add(file);
            return file;
        }

        [UnityTest]
        public IEnumerator ViewModelInstance_IsAvailableAfterLoad()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                Assert.IsNotNull(m_widget.StateMachine.ViewModelInstance,
                    $"ViewModelInstance should be available after loading for asset {testAsset.addressableAssetPath}");


            }
        }



        [UnityTest]
        public IEnumerator ViewModelInstance_HasExpectedProperties()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");


                ViewModelInfo viewModelInfo = testAsset.GetDefaultArtboardViewModelInfo();
                foreach (var propInfo in viewModelInfo.Properties)
                {
                    propInfo.Validate(viewModelInstance, testAsset.addressableAssetPath);
                }



            }
        }

        [UnityTest]
        public IEnumerator EnumProperty_HasExpectedValues()
        {
            List<DataBindingTestAsset> testAssetsWithEnums = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            Assert.Greater(testAssetsWithEnums.Count, 0,
                "At least one test asset should have enum properties defined");

            foreach (var testAsset in testAssetsWithEnums)
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                foreach (var enumProp in testAsset.expectedEnumProperties)
                {
                    var prop = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>(enumProp.PropertyName);
                    Assert.IsNotNull(prop, $"Enum property '{enumProp.PropertyName}' should exist in {testAsset.addressableAssetPath}");

                    // Find the corresponding enum type definition
                    var enumType = testAsset.enumTypesInFile.FirstOrDefault(et => et.TypeId == enumProp.EnumTypeId);
                    Assert.IsNotNull(enumType, $"Enum type '{enumProp.EnumTypeId}' should be defined for property '{enumProp.PropertyName}'");

                    // Check that the enum has the expected values
                    Assert.AreEqual(prop.EnumValues.Count, prop.EnumValues.Count,
                        $"Enum '{enumProp.PropertyName}' should have {prop.Value.Length} values in {testAsset.addressableAssetPath}");

                    for (int i = 0; i < prop.EnumValues.Count; i++)
                    {
                        Assert.AreEqual(enumType.Values[i], prop.EnumValues[i],
                            $"Enum '{enumProp.PropertyName}' value at index {i} should be '{prop.Value[i]}' in {testAsset.addressableAssetPath}");
                    }
                }

            }
        }

        [UnityTest]
        public IEnumerator PropertyValues_CanBeSetAndRead()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Set and verify each property
                foreach (var kvp in testAsset.testPropertyValuesToSet)
                {

                    if (kvp.Value.PropertyType == typeof(ViewModelInstanceStringProperty))
                    {
                        var prop = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(kvp.Key);
                        Assert.IsNotNull(prop, $"String property '{kvp.Key}' should exist in {testAsset.addressableAssetPath}");
                        prop.Value = kvp.Value.ValueToSet as string;
                        Assert.AreEqual(kvp.Value.ValueToSet, prop.Value,
                            $"Property '{kvp.Key}' value should be '{kvp.Value.ValueToSet}' in {testAsset.addressableAssetPath}");
                    }
                    else if (kvp.Value.PropertyType == typeof(ViewModelInstanceNumberProperty))
                    {
                        var prop = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(kvp.Key);
                        Assert.IsNotNull(prop, $"Number property '{kvp.Key}' should exist in {testAsset.addressableAssetPath}");
                        float floatValue = (float)kvp.Value.ValueToSet;
                        prop.Value = floatValue;
                        Assert.AreEqual(floatValue, prop.Value,
                            $"Property '{kvp.Key}' value should be '{floatValue}' in {testAsset.addressableAssetPath}");
                    }
                    else if (kvp.Value.PropertyType == typeof(ViewModelInstanceBooleanProperty))
                    {
                        var prop = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>(kvp.Key);
                        Assert.IsNotNull(prop, $"Boolean property '{kvp.Key}' should exist in {testAsset.addressableAssetPath}");
                        bool boolValue = (bool)kvp.Value.ValueToSet;
                        prop.Value = boolValue;
                        Assert.AreEqual(boolValue, prop.Value,
                            $"Property '{kvp.Key}' value should be '{boolValue}' in {testAsset.addressableAssetPath}");
                    }
                    else if (kvp.Value.PropertyType == typeof(ViewModelInstanceColorProperty))
                    {
                        var prop = viewModelInstance.GetProperty<ViewModelInstanceColorProperty>(kvp.Key);
                        Assert.IsNotNull(prop, $"Color property '{kvp.Key}' should exist in {testAsset.addressableAssetPath}");

                        // Test both Color and Color32 APIs
                        if (kvp.Value.ValueToSet is Color32 color32Value)
                        {
                            prop.Value32 = color32Value;

                            // Compare color components individually since Color32 equality might not work as expected
                            Assert.AreEqual(color32Value.r, prop.Value32.r,
                                $"Property '{kvp.Key}' red component should be '{color32Value.r}' in {testAsset.addressableAssetPath}");
                            Assert.AreEqual(color32Value.g, prop.Value32.g,
                                $"Property '{kvp.Key}' green component should be '{color32Value.g}' in {testAsset.addressableAssetPath}");
                            Assert.AreEqual(color32Value.b, prop.Value32.b,
                                $"Property '{kvp.Key}' blue component should be '{color32Value.b}' in {testAsset.addressableAssetPath}");
                            Assert.AreEqual(color32Value.a, prop.Value32.a,
                                $"Property '{kvp.Key}' alpha component should be '{color32Value.a}' in {testAsset.addressableAssetPath}");

                            // Also test that Color property returns the same value
                            UnityEngine.Color color = prop.Value;
                            Assert.AreEqual(color32Value.r / 255f, color.r, 0.01f,
                                $"Color.r should match Color32.r for property '{kvp.Key}'");
                            Assert.AreEqual(color32Value.g / 255f, color.g, 0.01f,
                                $"Color.g should match Color32.g for property '{kvp.Key}'");
                            Assert.AreEqual(color32Value.b / 255f, color.b, 0.01f,
                                $"Color.b should match Color32.b for property '{kvp.Key}'");
                            Assert.AreEqual(color32Value.a / 255f, color.a, 0.01f,
                                $"Color.a should match Color32.a for property '{kvp.Key}'");
                        }
                        else if (kvp.Value.ValueToSet is UnityEngine.Color colorValue)
                        {
                            prop.Value = colorValue;

                            // Compare color components with small delta for floating point precision
                            Assert.AreEqual(colorValue.r, prop.Value.r, 0.01f,
                                $"Property '{kvp.Key}' red component should be '{colorValue.r}' in {testAsset.addressableAssetPath}");
                            Assert.AreEqual(colorValue.g, prop.Value.g, 0.01f,
                                $"Property '{kvp.Key}' green component should be '{colorValue.g}' in {testAsset.addressableAssetPath}");
                            Assert.AreEqual(colorValue.b, prop.Value.b, 0.01f,
                                $"Property '{kvp.Key}' blue component should be '{colorValue.b}' in {testAsset.addressableAssetPath}");
                            Assert.AreEqual(colorValue.a, prop.Value.a, 0.01f,
                                $"Property '{kvp.Key}' alpha component should be '{colorValue.a}' in {testAsset.addressableAssetPath}");

                            // Also test that Color32 property returns the equivalent value
                            Color32 color32 = prop.Value32;
                            Assert.AreEqual((byte)(colorValue.r * 255), color32.r,
                                $"Color32.r should match Color.r for property '{kvp.Key}'");
                            Assert.AreEqual((byte)(colorValue.g * 255), color32.g,
                                $"Color32.g should match Color.g for property '{kvp.Key}'");
                            Assert.AreEqual((byte)(colorValue.b * 255), color32.b,
                                $"Color32.b should match Color.b for property '{kvp.Key}'");
                            Assert.AreEqual((byte)(colorValue.a * 255), color32.a,
                                $"Color32.a should match Color.a for property '{kvp.Key}'");
                        }
                    }
                    else if (kvp.Value.PropertyType == typeof(ViewModelInstanceEnumProperty))
                    {
                        var prop = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>(kvp.Key);
                        Assert.IsNotNull(prop, $"Enum property '{kvp.Key}' should exist in {testAsset.addressableAssetPath}");
                        prop.Value = kvp.Value.ValueToSet as string;
                        Assert.AreEqual(kvp.Value.ValueToSet, prop.Value,
                            $"Property '{kvp.Key}' value should be '{kvp.Value.ValueToSet}' in {testAsset.addressableAssetPath}");
                    }

                }

            }
        }

        private List<PropertyInfo> GetPropertyInfoOfType(DataBindingTestAsset testAsset, ViewModelDataType propertyType)
        {
            return testAsset.GetDefaultArtboardViewModelInfo().Properties
                .Where(p => p.Type == propertyType)
                .ToList();
        }

        private List<DataBindingTestAsset> GetTestAssetsWithPropertyType(ViewModelDataType propertyType)
        {
            return GetTestAssetInfo()
                .Where(ta => ta.expectedViewModelsInFile != null && ta.expectedViewModelsInFile.Length > 0 &&
                            ta.expectedViewModelsInFile.Any(vm => vm.Properties.Any(p => p.Type == propertyType) && vm.Name == ta.defaultArtboardViewModelName))
                .ToList();
        }

        [UnityTest]
        public IEnumerator PropertyValueChanges_TriggerCallbacks()
        {
            List<DataBindingTestAsset> testAssetsWithStringProperties = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            Assert.Greater(testAssetsWithStringProperties.Count, 0,
                "At least one test asset should have string properties defined");

            foreach (var testAsset in testAssetsWithStringProperties)
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Get a string property to test callbacks
                var prop = GetPropertyInfoOfType(testAsset, ViewModelDataType.String).FirstOrDefault();
                Assert.IsNotNull(prop, $"String property should exist in {testAsset.addressableAssetPath}");
                string propName = prop.Name;
                var stringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(propName);
                Assert.IsNotNull(stringProp, $"String property '{propName}' should exist in {testAsset.addressableAssetPath}");

                bool callbackTriggered = false;
                string expectedValue = "Test Value " + Guid.NewGuid().ToString().Substring(0, 8); // Unique value

                stringProp.OnValueChanged += (newValue) =>
                {
                    callbackTriggered = true;
                    Assert.AreEqual(expectedValue, newValue);
                    Assert.AreEqual(newValue, stringProp.Value,
                        $"Property '{propName}' value should be '{expectedValue}' in {testAsset.addressableAssetPath}");
                };

                stringProp.Value = expectedValue;

                yield return null;

                Assert.IsTrue(callbackTriggered,
                    $"Callback should have been triggered for property '{propName}' in {testAsset.addressableAssetPath}");

            }
        }


        [UnityTest]
        public IEnumerator PropertyAccessWithWrongType_ReturnsNullAndLogsWarning()
        {
            var testAssetInfo = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            foreach (var testAsset in testAssetInfo)
            {
                Asset riveAsset = null;
                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Case 1: String property accessed as number property
                string stringPropName = GetPropertyInfoOfType(testAsset, ViewModelDataType.String).FirstOrDefault()?.Name;
                if (stringPropName != null)
                {
                    // First verify it works correctly with the right type
                    var stringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(stringPropName);
                    Assert.IsNotNull(stringProp, $"String property '{stringPropName}' should exist in {testAsset.addressableAssetPath}");

                    // Clear logs and try with wrong type
                    mockLogger.Clear();
                    var wrongTypeProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(stringPropName);

                    // Should return null and log a warning
                    Assert.IsNull(wrongTypeProp, $"String property accessed as number should return null in {testAsset.addressableAssetPath}");
                    Assert.IsTrue(mockLogger.LoggedWarnings.Count > 0 || mockLogger.LoggedErrors.Count > 0,
                        $"Warning should be logged when accessing string property as number in {testAsset.addressableAssetPath}");
                }

                // Case 2: Enum property accessed as string property
                string enumPropName = GetPropertyInfoOfType(testAsset, ViewModelDataType.Enum).FirstOrDefault()?.Name;
                if (enumPropName != null)
                {
                    // Verify correct access first
                    var enumProp = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>(enumPropName);
                    Assert.IsNotNull(enumProp, $"Enum property '{enumPropName}' should exist in {testAsset.addressableAssetPath}");

                    // Clear logs and try with wrong type
                    mockLogger.Clear();
                    var wrongTypeProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(enumPropName);

                    // Should return null and log a warning
                    Assert.IsNull(wrongTypeProp, $"Enum property accessed as string should return null in {testAsset.addressableAssetPath}");
                    Assert.IsTrue(mockLogger.LoggedWarnings.Count > 0 || mockLogger.LoggedErrors.Count > 0,
                        $"Warning should be logged when accessing enum property as string in {testAsset.addressableAssetPath}");
                }

                // Case 3: Number property accessed as boolean property
                string numberPropName = GetPropertyInfoOfType(testAsset, ViewModelDataType.Number).FirstOrDefault()?.Name;
                if (numberPropName != null)
                {
                    // Verify correct access first
                    var numberProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(numberPropName);
                    Assert.IsNotNull(numberProp, $"Number property '{numberPropName}' should exist in {testAsset.addressableAssetPath}");

                    // Clear logs and try with wrong type
                    mockLogger.Clear();
                    var wrongTypeProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>(numberPropName);

                    // Should return null and log a warning
                    Assert.IsNull(wrongTypeProp, $"Number property accessed as boolean should return null in {testAsset.addressableAssetPath}");
                    Assert.IsTrue(mockLogger.LoggedWarnings.Count > 0 || mockLogger.LoggedErrors.Count > 0,
                        $"Warning should be logged when accessing number property as boolean in {testAsset.addressableAssetPath}");
                }

                // Case 4: String property accessed as enum property
                // This caused crashes in the past
                string stringPropName2 = GetPropertyInfoOfType(testAsset, ViewModelDataType.String).FirstOrDefault()?.Name;
                if (stringPropName2 != null)
                {
                    // Verify correct access first
                    var stringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(stringPropName2);
                    Assert.IsNotNull(stringProp, $"String property '{stringPropName2}' should exist in {testAsset.addressableAssetPath}");

                    // Clear logs and try with wrong type
                    mockLogger.Clear();
                    var wrongTypeProp = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>(stringPropName2);

                    // Should return null and log a warning
                    Assert.IsNull(wrongTypeProp, $"String property accessed as enum should return null in {testAsset.addressableAssetPath}");
                    Assert.IsTrue(mockLogger.LoggedWarnings.Count > 0 || mockLogger.LoggedErrors.Count > 0,
                        $"Warning should be logged when accessing string property as enum in {testAsset.addressableAssetPath}");
                }

            }
        }

        [UnityTest]
        public IEnumerator TriggerProperty_FiresCallback()
        {
            List<DataBindingTestAsset> testAssetsWithTriggers = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            foreach (var testAsset in testAssetsWithTriggers)
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Get a trigger property to test
                var prop = GetPropertyInfoOfType(testAsset, ViewModelDataType.Trigger).FirstOrDefault();
                Assert.IsNotNull(prop, $"Trigger property should exist in {testAsset.addressableAssetPath}");
                string propName = prop.Name;
                var triggerProp = viewModelInstance.GetProperty<ViewModelInstanceTriggerProperty>(propName);
                Assert.IsNotNull(triggerProp, $"Trigger property '{propName}' should exist in {testAsset.addressableAssetPath}");

                bool callbackTriggered = false;
                triggerProp.OnTriggered += () =>
                {
                    callbackTriggered = true;
                };

                triggerProp.Trigger();

                yield return null;

                Assert.IsTrue(callbackTriggered,
                    $"Trigger callback should have been triggered for property '{propName}' in {testAsset.addressableAssetPath}");


            }
        }

        [UnityTest]
        public IEnumerator TriggerProperty_Orchestrator_AutoMode_FiresOncePerTrigger()
        {
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Auto;

            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            var triggerProp = viewModelInstance.GetTriggerProperty("onFormSubmit");
            Assert.IsNotNull(triggerProp, "Trigger property should exist");

            int callbackCount = 0;
            triggerProp.OnTriggered += () => callbackCount++;

            triggerProp.Trigger();

            Assert.AreEqual(0, callbackCount, "Trigger callback should not fire before a manual panel tick.");

            // Give orchestrator at least one full scheduling cycle plus an extra frame
            // to catch accidental duplicate callback delivery.
            yield return null;
            yield return null;

            Assert.AreEqual(1, callbackCount, "Trigger callback should fire exactly once in Auto mode.");
        }

        [UnityTest]
        public IEnumerator TriggerProperty_HasChanged_IsFalseAfterClearAndStaysFalse()
        {
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Auto;

            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            var triggerProp = viewModelInstance.GetTriggerProperty("onFormSubmit");
            Assert.IsNotNull(triggerProp, "Trigger property should exist");

            int callbackCount = 0;
            triggerProp.OnTriggered += () => callbackCount++;

            triggerProp.Trigger();

            // Give orchestrator at least one full scheduling cycle plus an extra frame
            // so the initial trigger is delivered.
            yield return null;
            yield return null;

            triggerProp.ClearChanges();
            Assert.IsFalse(triggerProp.HasChanged,
                "HasChanged should be false immediately after ClearChanges().");

            yield return null;
            yield return null;

            Assert.IsFalse(triggerProp.HasChanged,
                "HasChanged should stay false across extra frames after ClearChanges().");
            Assert.AreEqual(1, callbackCount, "Trigger should not re-fire after ClearChanges().");
        }

        [UnityTest]
        public IEnumerator BooleanProperty_FalseValue_ReadsBackAsFalse()
        {
            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            var boolProp = viewModelInstance.GetBooleanProperty("agreedToTerms");
            if (boolProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Boolean).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one boolean property");
                boolProp = viewModelInstance.GetBooleanProperty(fallback.Name);
            }
            Assert.IsNotNull(boolProp, "Boolean property should exist");

            boolProp.Value = false;
            Assert.IsFalse(boolProp.Value, "Boolean property should read back false after being set to false.");
        }

        [UnityTest]
        public IEnumerator TriggerProperty_Orchestrator_ManualMode_FiresOncePerTriggerAfterTick()
        {
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Manual;

            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            var triggerProp = viewModelInstance.GetProperty<ViewModelInstanceTriggerProperty>("onFormSubmit");
            if (triggerProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Trigger).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one trigger property");
                triggerProp = viewModelInstance.GetProperty<ViewModelInstanceTriggerProperty>(fallback.Name);
            }
            Assert.IsNotNull(triggerProp, "Trigger property should exist");

            int callbackCount = 0;
            triggerProp.OnTriggered += () => callbackCount++;

            triggerProp.Trigger();

            // In Manual mode, callback should not process until the panel is ticked.
            yield return null;
            Assert.AreEqual(0, callbackCount, "Trigger callback should not fire before a manual panel tick.");

            m_panel.Tick(0.016f);
            yield return null;
            yield return null;

            Assert.AreEqual(1, callbackCount, "Trigger callback should fire exactly once after manual tick.");
        }

        [UnityTest]
        public IEnumerator NumberProperty_Orchestrator_AutoMode_FiresOncePerSet()
        {
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Auto;

            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            var numberProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>("age");
            if (numberProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Number).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one number property");
                numberProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(fallback.Name);
            }
            Assert.IsNotNull(numberProp, "Number property should exist");

            int callbackCount = 0;
            numberProp.OnValueChanged += (_) => callbackCount++;

            // Set to a different value to force a change.
            numberProp.Value = numberProp.Value + 1f;

            // Give orchestrator at least one full scheduling cycle plus an extra frame
            // to catch accidental duplicate callback delivery.
            yield return null;
            yield return null;

            Assert.AreEqual(1, callbackCount, "Number callback should fire exactly once for one value set in Auto mode.");
        }

        [UnityTest]
        public IEnumerator BlockingReadInOnValueChanged_DoesNotTripTheGuard()
        {
            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var numberProp = m_widget.StateMachine.ViewModelInstance.GetProperty<ViewModelInstanceNumberProperty>("age");
            if (numberProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Number).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one number property");
                numberProp = m_widget.StateMachine.ViewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(fallback.Name);
            }

            float readInCallback = float.NaN;
            numberProp.OnValueChanged += (_) => readInCallback = numberProp.Value;
            float expected = numberProp.Value + 1f;
            numberProp.Value = expected;

            yield return null;
            yield return null;

            Assert.AreEqual(expected, readInCallback);
            Assert.IsFalse(mockLogger.LoggedErrorsContains("no-wait"));
        }

        // Loads the person view model on an async, manually ticked panel.
        private IEnumerator LoadPersonOnAsyncPanel(Action<DataBindingTestAsset> onLoaded)
        {
            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}"));

            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Manual;
            m_panel.ThreadingMode = ThreadingMode.BackgroundThread;
            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);
            m_panel.JoinAdvance();
            PropertyCallbacksHub.Instance.JoinProducerCapture();
            onLoaded(testAsset);
        }

        private NumberPropertyHandle AgeProperty()
        {
            var instance = m_widget.StateMachineHandle.GetViewModelInstance();
            Assert.IsNotNull(instance, "Expected the bound instance");
            return instance.GetNumberProperty("age");
        }

        // Reads a handle's value now, for test setup.
        private static float ValueOf(NumberPropertyHandle number)
        {
            Future<float> read = number.GetValueAsync();
            PropertyCallbacksHub.Instance.JoinProducerCapture();
            Assert.IsTrue(read.IsDone, "The read should have landed.");
            return read.Result;
        }

        // Holds the producer until the returned gate is set.
        private static ManualResetEventSlim HoldProducer()
        {
            var started = new ManualResetEventSlim(false);
            var gate = new ManualResetEventSlim(false);
            ServerGate.Hold(started, gate);
            Assert.IsTrue(started.Wait(2000), "The producer should have picked the job up.");
            return gate;
        }

        private void TickAndCapture()
        {
            m_panel.Tick(0.016f);
            Orchestrator.Instance.RunTickPass();
        }

        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator ReadsAndChangeCallbacks_NeverGoNewThenOld()
        {
            yield return LoadPersonOnAsyncPanel(_ => { });
            var number = AgeProperty();
            float start = ValueOf(number);
            var seen = new List<float>();
            number.Subscribe(seen.Add);

            var gate = HoldProducer();
            try
            {
                Future<float> before = number.GetValueAsync();
                before.Completed += read => seen.Add(read.Result);
                number.SetValue(start + 1f);
                TickAndCapture();
                Future<float> after = number.GetValueAsync();
                after.Completed += read => seen.Add(read.Result);
            }
            finally
            {
                gate.Set();
            }
            m_panel.JoinAdvance();
            PropertyCallbacksHub.Instance.JoinProducerCapture();

            CollectionAssert.AreEqual(new[] { start, start + 1f, start + 1f }, seen);
        }

        [UnityTest]
        public IEnumerator Read_DoesNotStopSubscriptions()
        {
            yield return LoadPersonOnAsyncPanel(_ => { });
            var number = AgeProperty();
            int callbackCount = 0;
            number.Subscribe(_ => callbackCount++);

            number.SetValue(ValueOf(number) + 2f);
            Future<float> read = number.GetValueAsync();
            PropertyCallbacksHub.Instance.JoinProducerCapture();
            Assert.IsTrue(read.IsDone);

            TickAndCapture();
            m_panel.JoinAdvance();
            PropertyCallbacksHub.Instance.JoinProducerCapture();

            Assert.AreEqual(1, callbackCount);
        }

        [UnityTest]
        public IEnumerator WaitForCompletionOnARead_InsideASubscription_Returns()
        {
            yield return LoadPersonOnAsyncPanel(_ => { });
            var number = AgeProperty();
            float expected = ValueOf(number) + 3f;
            float readInside = float.NaN;
            number.Subscribe(_ => readInside = number.GetValueAsync().WaitForCompletion());

            number.SetValue(expected);
            TickAndCapture();
            m_panel.JoinAdvance();
            PropertyCallbacksHub.Instance.JoinProducerCapture();

            Assert.AreEqual(expected, readInside);
            Assert.AreEqual(0, mockLogger.LoggedExceptions.Count);
        }

        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator NestedPollInACallback_DoesNotReorder()
        {
            yield return LoadPersonOnAsyncPanel(_ => { });
            var number = AgeProperty();
            float start = ValueOf(number);
            var log = new List<float>();
            // Polls before logging, so a nested delivery of the next capture
            // would log the newer value first.
            number.Subscribe(value =>
            {
                PropertyCallbacksHub.Instance.FlushCapturedCallbacks();
                log.Add(value);
            });

            var gate = HoldProducer();
            try
            {
                number.SetValue(start + 1f);
                PropertyCallbacksHub.Instance.SubmitProducerCapture();
                number.SetValue(start + 2f);
                PropertyCallbacksHub.Instance.SubmitPointerCapture();
            }
            finally
            {
                gate.Set();
            }
            PropertyCallbacksHub.Instance.JoinProducerCapture();

            CollectionAssert.AreEqual(new[] { start + 1f, start + 2f }, log);
        }

        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator Read_OnADisposedInstance_Fails()
        {
            File riveFile = null;
            yield return LoadDataBindingFile(file => riveFile = file);
            var instance = riveFile.GetViewModelByName("PersonViewModel").CreateInstance();
            var number = instance.GetProperty<ViewModelInstanceNumberProperty>("age");

            Future<float> read;
            var gate = HoldProducer();
            try
            {
                read = number.GetValueAsync();
                instance.Dispose();
            }
            finally
            {
                gate.Set();
            }
            PropertyCallbacksHub.Instance.JoinProducerCapture();

            Assert.AreEqual(FutureStatus.Failed, read.Status);
            Assert.IsInstanceOf<ObjectDisposedException>(read.Exception);
        }

        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator RemovingAPanelMidFlight_StillDelivers()
        {
            yield return LoadPersonOnAsyncPanel(_ => { });
            var number = AgeProperty();
            float start = ValueOf(number);
            int callbackCount = 0;
            number.Subscribe(_ => callbackCount++);

            var gate = HoldProducer();
            try
            {
                number.SetValue(start + 4f);
                TickAndCapture();
                Assert.IsTrue(PropertyCallbacksHub.Instance.ProducerCapturePending);
                m_panel.gameObject.SetActive(false);
            }
            finally
            {
                gate.Set();
            }
            PropertyCallbacksHub.Instance.JoinProducerCapture();

            Assert.AreEqual(1, callbackCount);
        }

        [UnityTest]
        public IEnumerator BooleanProperty_FiresCallbackOnSubsequentChanges()
        {
            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            var boolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>("agreedToTerms");
            if (boolProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Boolean).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one boolean property");
                boolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>(fallback.Name);
            }
            Assert.IsNotNull(boolProp, "Boolean property should exist");

            boolProp.Value = false;
            yield return null;

            int callbackCount = 0;
            boolProp.OnValueChanged += (_) => callbackCount++;

            boolProp.Value = true;
            yield return null;
            Assert.AreEqual(1, callbackCount, "Boolean callback should fire on first change (false -> true).");

            boolProp.Value = false;
            yield return null;
            Assert.AreEqual(2, callbackCount, "Boolean callback should fire on second change (true -> false).");

            boolProp.Value = true;
            yield return null;
            Assert.AreEqual(3, callbackCount, "Boolean callback should fire on third change (false -> true again).");
        }

        [UnityTest]
        public IEnumerator BooleanProperty_Orchestrator_AutoMode_FiresOncePerSet()
        {
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Auto;

            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            var boolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>("agreedToTerms");
            if (boolProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Boolean).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one boolean property");
                boolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>(fallback.Name);
            }
            Assert.IsNotNull(boolProp, "Boolean property should exist");

            bool initialValue = boolProp.Value;

            int callbackCount = 0;
            boolProp.OnValueChanged += (_) => callbackCount++;

            // First change
            boolProp.Value = !initialValue;

            yield return null;
            yield return null;

            Assert.AreEqual(1, callbackCount, "Boolean callback should fire exactly once for the first value set in Auto mode.");

            // Second change — this is the case reported as broken
            boolProp.Value = initialValue;

            yield return null;
            yield return null;

            Assert.AreEqual(2, callbackCount, "Boolean callback should fire exactly once for the second value set in Auto mode.");
        }

        [UnityTest]
        public IEnumerator EnumProperty_CanBeSetByValueAndIndex()
        {
            // Only test assets with enum properties defined
            List<DataBindingTestAsset> testAssetsWithEnums = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            Assert.Greater(testAssetsWithEnums.Count, 0,
                "At least one test asset should have enum properties defined");

            foreach (var testAsset in testAssetsWithEnums)
            {

                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Get an enum property to test
                string propName = testAsset.expectedEnumProperties[0]?.PropertyName;
                var enumProp = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>(propName);
                Assert.IsNotNull(enumProp, $"Enum property '{propName}' should exist in {testAsset.addressableAssetPath}");

                // Ensure we have enum values to test with
                Assert.IsTrue(enumProp.EnumValues.Count > 0,
                    $"Enum property '{propName}' should have at least one value in {testAsset.addressableAssetPath}");

                // Test setting by value
                string enumValue = enumProp.EnumValues[0];
                enumProp.Value = enumValue;
                Assert.AreEqual(enumValue, enumProp.Value,
                    $"Enum value should be '{enumValue}' in {testAsset.addressableAssetPath}");

                // Test setting by index (if we have at least 2 values)
                if (enumProp.EnumValues.Count > 1)
                {
                    enumProp.ValueIndex = 1;
                    Assert.AreEqual(1, enumProp.ValueIndex,
                        $"Enum index should be 1 in {testAsset.addressableAssetPath}");
                    Assert.AreEqual(enumProp.EnumValues[1], enumProp.Value,
                        $"Enum value should be '{enumProp.EnumValues[1]}' in {testAsset.addressableAssetPath}");
                }


            }
        }

        [UnityTest]
        public IEnumerator EnumProperty_SystemEnumsHaveValuesAndAcceptEachOne()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_system_enum_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load the system enum test asset."));

            File riveFile = LoadAndTrackFile(riveAsset);
            Assert.IsNotNull(riveFile);

            int enumProperties = 0;
            foreach (ViewModel viewModel in riveFile.ViewModels)
            {
                ViewModelInstance instance = viewModel.CreateDefaultInstance() ?? viewModel.CreateInstance();
                Assert.IsNotNull(instance, $"Couldn't make an instance of '{viewModel.Name}'.");

                foreach (ViewModelPropertyData property in viewModel.Properties)
                {
                    if (property.Type != ViewModelDataType.Enum)
                    {
                        continue;
                    }
                    enumProperties++;

                    ViewModelInstanceEnumProperty enumProperty = instance.GetEnumProperty(property.Name);
                    Assert.IsNotNull(enumProperty, $"'{viewModel.Name}.{property.Name}' should resolve.");
                    Assert.Greater(enumProperty.EnumValues.Count, 0, $"'{viewModel.Name}.{property.Name}' should have values.");

                    foreach (string value in enumProperty.EnumValues)
                    {
                        enumProperty.Value = value;
                        Assert.AreEqual(value, enumProperty.Value, $"'{viewModel.Name}.{property.Name}' should take '{value}'.");
                    }
                }
            }

            Assert.Greater(enumProperties, 0, "The file should have enum properties.");
        }

        [UnityTest]
        public IEnumerator ImageProperty_CanBeSetAndTriggersCallback()
        {

            string testAssetPath = TestAssetReferences.riv_image_db_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, "ViewModelInstance should exist");

            var imageProp = viewModelInstance.GetProperty<ViewModelInstanceImageProperty>("image");
            Assert.IsNotNull(imageProp, "Image property should exist");

            // minimal test image bytes (1x1 PNG)
            byte[] testImageBytes1 = new byte[] {
                0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D,
                0x49, 0x48, 0x44, 0x52, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
                0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53, 0xDE, 0x00, 0x00, 0x00,
                0x0C, 0x49, 0x44, 0x41, 0x54, 0x08, 0xD7, 0x63, 0xF8, 0x0F, 0x00, 0x00,
                0x01, 0x00, 0x01, 0x5C, 0xC2, 0x8A, 0x8E, 0x00, 0x00, 0x00, 0x00, 0x49,
                0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82
            };

            // different test image bytes (1x1 PNG with different color)
            byte[] testImageBytes2 = new byte[] {
                0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D,
                0x49, 0x48, 0x44, 0x52, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
                0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53, 0xDE, 0x00, 0x00, 0x00,
                0x0C, 0x49, 0x44, 0x41, 0x54, 0x08, 0xD7, 0x63, 0xFC, 0x0F, 0x00, 0x00,
                0x01, 0x00, 0x01, 0x60, 0xC2, 0x8A, 0x8E, 0x00, 0x00, 0x00, 0x00, 0x49,
                0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82
            };

            var testImage1 = OutOfBandAsset.Create<ImageOutOfBandAsset>(testImageBytes1);
            var testImage2 = OutOfBandAsset.Create<ImageOutOfBandAsset>(testImageBytes2);

            testImage1.Load();
            testImage2.Load();

            try
            {

                bool callbackTriggered = false;

                imageProp.OnValueChanged += () =>
                {
                    callbackTriggered = true;
                };

                // Test setting image
                imageProp.Value = testImage1;
                yield return null;

                Assert.IsTrue(callbackTriggered, "Callback should be triggered when image is set");

                // Test setting different image
                callbackTriggered = false;
                imageProp.Value = testImage2;
                yield return null;

                Assert.IsTrue(callbackTriggered, "Callback should be triggered when image is changed");

                // Test setting null to clear image
                callbackTriggered = false;

                imageProp.Value = null;
                yield return null;

                Assert.IsTrue(callbackTriggered, "Callback should still be triggered when image is set to null");

                Assert.IsFalse(mockLogger.LoggedErrors.Count > 0 || mockLogger.LoggedWarnings.Count > 0,
                    "Should not log error when trying to set image to null");
            }
            finally
            {
                // Clean up
                if (testImage1 != null) testImage1.Unload();
                if (testImage2 != null) testImage2.Unload();
            }
        }

        [UnityTest]
        public IEnumerator ImageProperty_WithUnloadedAsset_LogsWarning()
        {

            string testAssetPath = TestAssetReferences.riv_image_db_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var imageProp = viewModelInstance.GetProperty<ViewModelInstanceImageProperty>("image");
            Assert.IsNotNull(imageProp, "Image property should exist");

            var unloadedImage = ScriptableObject.CreateInstance<ImageOutOfBandAsset>();
            // Don't load the image - it should have NativeAsset == IntPtr.Zero

            mockLogger.Clear();
            imageProp.Value = unloadedImage;

            Assert.IsTrue(mockLogger.LoggedWarnings.Any(w => w.Contains("unloaded")),
                "Should log warning when trying to set unloaded image asset");
        }

        [UnityTest]
        public IEnumerator FontProperty_CanBeSetAndTriggersCallback()
        {
            string testAssetPath = TestAssetReferences.riv_font_databinding_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, "ViewModelInstance should exist");

            var fontProp = viewModelInstance.GetFontProperty("font");
            Assert.IsNotNull(fontProp, "Font property should exist");

            FontOutOfBandAsset testFont = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<FontOutOfBandAsset>(
                TestAssetReferences.fontasset_sekuya_regular,
                (asset) => testFont = asset,
                () => Assert.Fail($"Failed to load font at {TestAssetReferences.fontasset_sekuya_regular}")
            );

            testFont.Load();

            try
            {
                bool callbackTriggered = false;

                fontProp.OnValueChanged += () =>
                {
                    callbackTriggered = true;
                };

                fontProp.Value = testFont;
                yield return null;

                Assert.IsTrue(callbackTriggered, "Callback should be triggered when font is set");

                callbackTriggered = false;
                fontProp.Value = null;
                yield return null;

                Assert.IsTrue(callbackTriggered, "Callback should be triggered when font is cleared");
            }
            finally
            {
                if (testFont != null) testFont.Unload();
            }
        }

        [UnityTest]
        public IEnumerator FontProperty_WithUnloadedAsset_LogsWarning()
        {
            string testAssetPath = TestAssetReferences.riv_font_databinding_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var fontProp = viewModelInstance.GetFontProperty("font");
            Assert.IsNotNull(fontProp, "Font property should exist");

            var unloadedFont = ScriptableObject.CreateInstance<FontOutOfBandAsset>();

            mockLogger.Clear();
            fontProp.Value = unloadedFont;

            Assert.IsTrue(mockLogger.LoggedWarnings.Any(w => w.Contains("unloaded")),
                "Should log warning when trying to set unloaded font asset");
        }

        [UnityTest]
        public IEnumerator ArtboardProperty_CanBeSetAndTriggersCallback()
        {
            string testAssetPath = TestAssetReferences.riv_artboard_db_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, "ViewModelInstance should exist");

            var artboardProp1 = viewModelInstance.GetProperty<ViewModelInstanceArtboardProperty>("artboard_1");
            Assert.IsNotNull(artboardProp1, "Artboard property 'artboard_1' should exist");

            var artboardProp2 = viewModelInstance.GetProperty<ViewModelInstanceArtboardProperty>("artboard_2");
            Assert.IsNotNull(artboardProp2, "Artboard property 'artboard_2' should exist");

            // Get color coded artboards from the file
            var blueArtboard1 = riveFile.BindableArtboard("ArtboardBlue");
            var redArtboard2 = riveFile.BindableArtboard("ArtboardRed");

            Assert.IsNotNull(blueArtboard1, "Blue artboard should exist in file");
            Assert.IsNotNull(redArtboard2, "Red artboard should exist in file");

            bool callback1Triggered = false;
            bool callback2Triggered = false;

            artboardProp1.OnValueChanged += () =>
            {
                callback1Triggered = true;
            };

            artboardProp2.OnValueChanged += () =>
            {
                callback2Triggered = true;
            };

            // Test setting artboards
            artboardProp1.Value = blueArtboard1;
            artboardProp2.Value = redArtboard2;

            yield return null;

            Assert.IsTrue(callback1Triggered, "Callback should be triggered when artboard_1 is set");
            Assert.IsTrue(callback2Triggered, "Callback should be triggered when artboard_2 is set");
            mockLogger.Clear();

            // Test setting to null
            callback1Triggered = false;
            artboardProp1.Value = null;
            yield return null;

            Assert.IsTrue(callback1Triggered, "Callback should be triggered when artboard is set to null");

            Assert.IsFalse(mockLogger.LoggedErrors.Count > 0 || mockLogger.LoggedWarnings.Count > 0,
                "Should not log error when setting artboard_1 to null");
        }

        [UnityTest]
        public IEnumerator ArtboardProperty_CanUseExternalFileArtboards()
        {
            string testAssetPath = TestAssetReferences.riv_artboard_db_test;
            string externalArtboardAssetPath = TestAssetReferences.riv_events_test;

            Asset riveAsset = null;
            Asset externalArtboardAsset = null;

            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                externalArtboardAssetPath,
                (asset) => externalArtboardAsset = asset,
                () => Assert.Fail($"Failed to load external artboard asset at {externalArtboardAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            File externalArtboardFile = LoadAndTrackFile(externalArtboardAsset);

            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, "ViewModelInstance should exist");

            var artboardProp1 = viewModelInstance.GetProperty<ViewModelInstanceArtboardProperty>("artboard_1");
            Assert.IsNotNull(artboardProp1, "Artboard property 'artboard_1' should exist");

            // Get an artboard from the events file
            var eventsArtboard = externalArtboardFile.BindableArtboard(externalArtboardFile.ArtboardName(0));
            Assert.IsNotNull(eventsArtboard, "Sample artboard should exist in external artboard file");

            bool callbackTriggered = false;

            artboardProp1.OnValueChanged += () =>
            {
                callbackTriggered = true;
            };

            // Test setting artboard from external file
            artboardProp1.Value = eventsArtboard;
            yield return null;

            Assert.IsTrue(callbackTriggered, "Callback should be triggered when artboard is set to external artboard");

        }

        [UnityTest]
        public IEnumerator BindableArtboard_SameNameReturnsDifferentInstances()
        {
            string testAssetPath = TestAssetReferences.riv_artboard_db_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var controlledViewModel = riveFile.GetViewModelByName("ControlledViewModel");
            Assert.IsNotNull(controlledViewModel, "ControlledViewModel should exist in test file");
            var controlledInstance = controlledViewModel.CreateInstance();
            Assert.IsNotNull(controlledInstance, "Expected to create ControlledViewModel instance");

            // The core runtime creates a new BindableArtboard (and underlying ArtboardInstance)
            // each time. We should mirror that behavior and not cache by name.
            string artboardName = "ArtboardBlue";
            var bindableArtboard1 = riveFile.BindableArtboard(artboardName);
            var bindableArtboard2 = riveFile.BindableArtboard(artboardName);
            var bindableArtboard3 = riveFile.BindableArtboard(artboardName);
            var bindableArtboardWithInstance1 = riveFile.BindableArtboard(artboardName, controlledInstance);
            var bindableArtboardWithInstance2 = riveFile.BindableArtboard(artboardName, controlledInstance);

            Assert.IsNotNull(bindableArtboard1, $"BindableArtboard '{artboardName}' should exist");
            Assert.IsNotNull(bindableArtboard2, $"BindableArtboard '{artboardName}' should exist on second call");
            Assert.IsNotNull(bindableArtboard3, $"BindableArtboard '{artboardName}' should exist on third call");
            Assert.IsNotNull(bindableArtboardWithInstance1,
                $"BindableArtboard '{artboardName}' with instance should exist on first call");
            Assert.IsNotNull(bindableArtboardWithInstance2,
                $"BindableArtboard '{artboardName}' with instance should exist on second call");

            Assert.AreEqual(artboardName, bindableArtboard1.Name,
                $"BindableArtboard Name should match '{artboardName}'");

            // Verify all calls return different instances
            Assert.AreNotSame(bindableArtboard1, bindableArtboard2,
                $"Multiple calls to BindableArtboard('{artboardName}') should return different instances");
            Assert.AreNotSame(bindableArtboard2, bindableArtboard3,
                $"Multiple calls to BindableArtboard('{artboardName}') should return different instances");
            Assert.AreNotSame(bindableArtboardWithInstance1, bindableArtboardWithInstance2,
                $"Multiple calls to BindableArtboard('{artboardName}', viewModelInstance) should return different instances");
            Assert.AreNotSame(bindableArtboard1, bindableArtboardWithInstance1,
                $"BindableArtboard('{artboardName}') and BindableArtboard('{artboardName}', viewModelInstance) should return different instances");

            // Test that different names return different instances
            string differentArtboardName = "ArtboardRed";
            var differentBindableArtboard = riveFile.BindableArtboard(differentArtboardName);

            Assert.IsNotNull(differentBindableArtboard, $"BindableArtboard '{differentArtboardName}' should exist");
            Assert.AreNotSame(bindableArtboard1, differentBindableArtboard,
                $"Different artboard names should return different instances");

            // Test that calling the same different name multiple times also returns different instances
            var differentBindableArtboard2 = riveFile.BindableArtboard(differentArtboardName);
            Assert.AreNotSame(differentBindableArtboard, differentBindableArtboard2,
                $"Multiple calls to BindableArtboard('{differentArtboardName}') should return different instances");

            mockLogger.Clear();
            var nullBindableArtboard = riveFile.BindableArtboard(null);
            Assert.IsNull(nullBindableArtboard, "BindableArtboard with null name should return null");
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0 || mockLogger.LoggedWarnings.Count > 0,
                "Should log error when trying to get BindableArtboard with null name");

            controlledInstance?.Dispose();
        }


        [UnityTest]
        public IEnumerator ListProperty_CanBeAccessedAndHasCorrectLength()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, "ViewModelInstance should exist");

            var listProperty = viewModelInstance.GetListProperty("items");

            if (listProperty != null)
            {
                Assert.IsNotNull(listProperty, "List property should exist");
                Assert.GreaterOrEqual(listProperty.Count, 0, "List length should be non-negative");

                var listPropertyViaGeneric = viewModelInstance.GetProperty<ViewModelInstanceListProperty>("items");
                Assert.AreSame(listProperty, listPropertyViaGeneric, "Both methods should return same instance");
            }
            else
            {
                Assert.Fail("No list property found in test asset");
            }
        }


        [UnityTest]
        public IEnumerator ListProperty_CanAddAndRemoveInstances()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var listProperty = viewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            // Get the view model type for list items
            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            int initialLength = listProperty.Count;

            // Create and add a new instance
            var newInstance = itemViewModel.CreateInstance();
            Assert.IsNotNull(newInstance, "Should be able to create new instance");

            listProperty.Add(newInstance);
            Assert.AreEqual(initialLength + 1, listProperty.Count, "Length should increase after adding instance");

            // Verify we can get the added instance
            var retrievedInstance = listProperty.GetInstanceAt(listProperty.Count - 1);
            Assert.IsNotNull(retrievedInstance, "Should be able to retrieve added instance");

            // Test that it is the same instance we added
            Assert.AreSame(newInstance, retrievedInstance, "Retrieved instance should be the same as added instance");

            // Remove the instance
            listProperty.Remove(newInstance);
            Assert.AreEqual(initialLength, listProperty.Count, "Length should return to original after removing instance");
        }

        [UnityTest]
        public IEnumerator ListProperty_RemoveMethod_RemovesEveryOccurenceOfInstance()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            m_widget.BindingMode = RiveWidget.DataBindingMode.Manual;
            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.Artboard.DefaultViewModel?.CreateInstance();
            if (viewModelInstance == null)
            {
                Assert.Fail("Failed to create view model instance from default artboard");
                yield break;
            }

            m_widget.StateMachine.BindViewModelInstance(viewModelInstance);

            var listProperty = viewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var instance1 = itemViewModel.CreateInstance();

            listProperty.Add(instance1);
            listProperty.Add(instance1);

            Assert.AreEqual(2, listProperty.Count, "Length should be 2 after adding instances");

            listProperty.Remove(instance1);
            Assert.AreEqual(0, listProperty.Count, "Length should be 0 after removing instance");
        }

        [UnityTest]
        public IEnumerator ListProperty_CanInsertInstanceAtIndex()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            m_widget.BindingMode = RiveWidget.DataBindingMode.Manual;
            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);


            var viewModelInstance = m_widget.Artboard.DefaultViewModel?.CreateInstance();
            if (viewModelInstance == null)
            {
                Assert.Fail("Failed to create view model instance from default artboard");
                yield break;
            }

            m_widget.StateMachine.BindViewModelInstance(viewModelInstance);

            var listProperty = viewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            // Get the view model type for list items
            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            Assert.AreEqual(0, listProperty.Count, "List should start empty");

            var instance1 = itemViewModel.CreateInstance();
            var instance2 = itemViewModel.CreateInstance();
            var instance3 = itemViewModel.CreateInstance();

            Assert.IsNotNull(instance1, "Should be able to create first instance");
            Assert.IsNotNull(instance2, "Should be able to create second instance");
            Assert.IsNotNull(instance3, "Should be able to create third instance");

            // Add first two instances
            listProperty.Add(instance1);
            listProperty.Add(instance2);

            int initialLength = listProperty.Count;
            Assert.AreEqual(2, initialLength, "Should have 2 items after adding");

            // Insert at the beginning
            listProperty.Insert(instance3, 0);
            Assert.AreEqual(initialLength + 1, listProperty.Count, "Length should increase after inserting instance");

            // Verify the inserted instance is at the correct position
            var retrievedInstance = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(retrievedInstance, "Should be able to retrieve inserted instance");
            Assert.AreSame(instance3, retrievedInstance, "Retrieved instance should be the same as inserted instance");

            // Verify the other instances shifted correctly
            Assert.AreSame(instance1, listProperty.GetInstanceAt(1), "First instance should now be at index 1");
            Assert.AreSame(instance2, listProperty.GetInstanceAt(2), "Second instance should now be at index 2");

            // Test inserting at an invalid index
            mockLogger.Clear();
            listProperty.Insert(itemViewModel.CreateInstance(), -1);
            Assert.IsTrue(mockLogger.LoggedWarnings.Count > 0 || mockLogger.LoggedErrors.Count > 0, "Should log warning when inserting at negative index");
            Assert.AreEqual(initialLength + 1, listProperty.Count, "Length should not change after failed insert");

            // Test inserting at the end
            var instance4 = itemViewModel.CreateInstance();
            listProperty.Insert(instance4, listProperty.Count);
            Assert.AreEqual(initialLength + 2, listProperty.Count, "Length should increase after inserting at end");
            Assert.AreSame(instance4, listProperty.GetInstanceAt(listProperty.Count - 1), "Instance should be at the end");
        }

        [UnityTest]
        public IEnumerator ListProperty_CanRemoveInstanceByIndex()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);


            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var listProperty = viewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var instance1 = itemViewModel.CreateInstance();
            var instance2 = itemViewModel.CreateInstance();

            listProperty.Add(instance1);
            listProperty.Add(instance2);

            int lengthAfterAdding = listProperty.Count;
            Assert.GreaterOrEqual(lengthAfterAdding, 2, "Should have at least 2 items after adding");

            // Remove by index
            listProperty.RemoveAt(lengthAfterAdding - 1);
            Assert.AreEqual(lengthAfterAdding - 1, listProperty.Count, "Length should decrease after removing by index");

            // Test bounds checking
            mockLogger.Clear();
            listProperty.RemoveAt(-1);
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0, "Should log error for negative index");

            mockLogger.Clear();
            listProperty.RemoveAt(listProperty.Count);
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0, "Should log error for out of bounds index");
        }

        [UnityTest]
        public IEnumerator ListProperty_CanSwapInstances()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var listProperty = viewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var instance1 = itemViewModel.CreateInstance();
            var instance2 = itemViewModel.CreateInstance();

            // We're setting different values to distinguish them
            var textProp1 = instance1.GetStringProperty("text");
            var textProp2 = instance2.GetStringProperty("text");

            if (textProp1 != null && textProp2 != null)
            {
                textProp1.Value = "First Item";
                textProp2.Value = "Second Item";
            }

            listProperty.Add(instance1);
            listProperty.Add(instance2);

            if (listProperty.Count >= 2)
            {
                // Get instances before swap
                var beforeSwapFirst = listProperty.GetInstanceAt(0);
                var beforeSwapSecond = listProperty.GetInstanceAt(1);

                // Swap instances
                listProperty.Swap(0, 1);

                // Verify swap occurred
                var afterSwapFirst = listProperty.GetInstanceAt(0);
                var afterSwapSecond = listProperty.GetInstanceAt(1);

                Assert.AreSame(beforeSwapFirst, afterSwapSecond, "First instance should now be at second position");
                Assert.AreSame(beforeSwapSecond, afterSwapFirst, "Second instance should now be at first position");
            }

            mockLogger.Clear();
            listProperty.Swap(0, 0);
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0, "Should log error when swapping same index");

            mockLogger.Clear();
            listProperty.Swap(-1, 0);
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0, "Should log error for negative index");

            mockLogger.Clear();
            listProperty.Swap(0, listProperty.Count);
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0, "Should log error for out of bounds index");
        }

        [UnityTest]
        public IEnumerator StringProperty_ReusesTheStringUntilItChanges()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var instance = m_widget.File.GetViewModelByName("TodoItem").CreateInstance();
            var text = instance.GetStringProperty("text");

            text.Value = "First";
            string first = text.Value;
            Assert.AreEqual("First", first);
            Assert.AreSame(first, text.Value, "An unchanged string shouldn't be read again.");

            text.Value = "Second";
            string second = text.Value;
            Assert.AreEqual("Second", second);
            Assert.AreSame(second, text.Value);

            text.Value = "";
            Assert.AreEqual("", text.Value);
        }

        [UnityTest]
        public IEnumerator ListProperty_GetInstanceAt_HandlesInvalidIndices()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var listProperty = viewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            // Test negative index
            mockLogger.Clear();
            var negativeResult = listProperty.GetInstanceAt(-1);
            Assert.IsNull(negativeResult, "Should return null for negative index");
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0, "Should log error for negative index");

            // Test out of bounds index
            mockLogger.Clear();
            var outOfBoundsResult = listProperty.GetInstanceAt(listProperty.Count);
            Assert.IsNull(outOfBoundsResult, "Should return null for out of bounds index");
            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0, "Should log error for out of bounds index");
        }

        [UnityTest]
        public IEnumerator ListProperty_OnChanged_TriggersWhenListModified()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var listProperty = boundViewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            int changeCallbackCount = 0;
            listProperty.OnChanged += () => changeCallbackCount++;

            // Test adding instance triggers callback
            var newInstance = itemViewModel.CreateInstance();
            listProperty.Add(newInstance);
            yield return null;

            Assert.AreEqual(1, changeCallbackCount, "OnChanged should be triggered when adding instance");

            // Test removing instance triggers callback
            listProperty.Remove(newInstance);
            yield return null;

            Assert.AreEqual(2, changeCallbackCount, "OnChanged should be triggered when removing instance");

            // Test removing by index triggers callback
            if (listProperty.Count > 0)
            {
                listProperty.RemoveAt(0);
                yield return null;

                Assert.AreEqual(3, changeCallbackCount, "OnChanged should be triggered when removing by index");
            }

            // Test swapping triggers callback
            if (listProperty.Count >= 2)
            {
                listProperty.Swap(0, 1);
                yield return null;

                Assert.AreEqual(4, changeCallbackCount, "OnChanged should be triggered when swapping instances");
            }
        }

        [UnityTest]
        public IEnumerator ListProperty_InstancePropertyCallbacks_TriggeredAfterAddingToList()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            var listProperty = boundViewModelInstance.GetListProperty("items");

            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var newInstance = itemViewModel.CreateInstance();
            Assert.IsNotNull(newInstance, "Should be able to create new instance");

            // Get a property from the instance to test callbacks
            var textProperty = newInstance.GetStringProperty("text");
            if (textProperty == null)
            {
                Assert.Fail("No text property found in item view model for callback testing");
                yield break;
            }

            int callbackCount = 0;
            string lastCallbackValue = null;

            textProperty.OnValueChanged += (value) =>
            {
                callbackCount++;
                lastCallbackValue = value;
            };

            // Set initial value before adding to list
            string initialValue = "Initial Value";
            textProperty.Value = initialValue;

            // Process callbacks for the standalone instance
            yield return null;

            Assert.AreEqual(1, callbackCount, "Callback should be triggered for standalone instance");
            Assert.AreEqual(initialValue, lastCallbackValue, "Callback should receive correct initial value");

            // Add the instance to the list
            listProperty.Add(newInstance);

            Assert.AreEqual(newInstance, listProperty.GetInstanceAt(listProperty.Count - 1),
                "Instance should be retrievable from list");

            // Reset callback tracking
            callbackCount = 0;
            lastCallbackValue = null;

            // Change the property value after adding to list
            string updatedValue = "Updated Value After Adding To List";
            textProperty.Value = updatedValue;

            // Process callbacks - this should work for instances in the list
            yield return null;

            Assert.AreEqual(1, callbackCount,
                "Callback should be triggered for instance property after adding to list");
            Assert.AreEqual(updatedValue, lastCallbackValue,
                "Callback should receive correct updated value");

            // Test that we can also access the property through the list and get the same callback behavior
            var retrievedInstance = listProperty.GetInstanceAt(listProperty.Count - 1);
            var retrievedTextProperty = retrievedInstance.GetStringProperty("text");

            Assert.AreSame(textProperty, retrievedTextProperty,
                "Property retrieved from list instance should be the same object");

            // Reset callback tracking again
            callbackCount = 0;
            lastCallbackValue = null;

            // Change value through the retrieved property
            string finalValue = "Final Value Through Retrieved Property";
            retrievedTextProperty.Value = finalValue;

            // Process callbacks through the retrieved instance
            yield return null;

            Assert.AreEqual(1, callbackCount,
                "Callback should be triggered when changing property through retrieved instance");
            Assert.AreEqual(finalValue, lastCallbackValue,
                "Callback should receive correct final value");

            // Verify both property references show the same value
            Assert.AreEqual(finalValue, textProperty.Value,
                "Original property reference should show updated value");
            Assert.AreEqual(finalValue, retrievedTextProperty.Value,
                "Retrieved property reference should show updated value");


            // Reset callback tracking again
            callbackCount = 0;
            lastCallbackValue = null;

            // Remove the instance from the list with removeInstance and verify that callbacks are not triggered
            listProperty.Remove(newInstance);

            yield return null;
            Assert.AreEqual(0, callbackCount,
                "Callback should not be triggered when removing instance from list");

            // Add the instance back to the list and then remove it by index
            listProperty.Add(newInstance);
            Assert.AreEqual(newInstance, listProperty.GetInstanceAt(listProperty.Count - 1),
                "Instance should be retrievable from list after re-adding");

            // Reset callback tracking again
            callbackCount = 0;
            lastCallbackValue = null;

            // Remove by index
            listProperty.RemoveAt(listProperty.Count - 1);

            yield return null;

            Assert.AreEqual(0, callbackCount,
                "Callback should not be triggered when removing instance by index");

        }

        [UnityTest]
        public IEnumerator ListProperty_InstancePropertyCallbacks_TriggeredAfterGettingItem()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(boundViewModelInstance, "ViewModelInstance should exist");

            var listProperty = boundViewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            // The default instance in this asset should come with at least 1 pre-populated item.
            Assert.IsTrue(listProperty.Count >= 1, "Default list instance should have at least 1 item");

            var itemInstance = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(itemInstance, "Should be able to retrieve first item from list");

            var textProperty = itemInstance.GetStringProperty("text");
            if (textProperty == null)
            {
                Assert.Fail("No text property found in list item view model for callback testing");
                yield break;
            }

            int callbackCount = 0;
            string lastCallbackValue = null;

            textProperty.OnValueChanged += (value) =>
            {
                callbackCount++;
                lastCallbackValue = value;
            };

            string updatedValue = "Updated Value After Getting Item";
            textProperty.Value = updatedValue;


            yield return null;

            Assert.AreEqual(1, callbackCount,
                "Callback should be triggered for list item instance property after getting item from list");
            Assert.AreEqual(updatedValue, lastCallbackValue,
                "Callback should receive correct updated value after getting item from list");
        }

        [UnityTest]
        public IEnumerator HandleCallbacks_ProcessesListItemProperty_WhenRetrievedFromList()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var rootInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(rootInstance, "ViewModelInstance should exist");

            var listProperty = rootInstance.GetListProperty("items");
            if (listProperty == null || listProperty.Count < 1)
            {
                Assert.Fail("No list items available in test asset");
                yield break;
            }

            var itemInstance = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(itemInstance, "Should be able to retrieve list item instance");

            var textProperty = itemInstance.GetStringProperty("text");
            Assert.IsNotNull(textProperty, "Text property should exist on list item instance");

            int callbackCount = 0;
            string lastCallbackValue = null;
            textProperty.OnValueChanged += (v) =>
            {
                callbackCount++;
                lastCallbackValue = v;
            };

            string updatedValue = "Legacy HandleCallbacks - Retrieved Item";
            textProperty.Value = updatedValue;

            // In the legacy path, root processes its own subscribed properties and traverses children.
#pragma warning disable CS0618
            rootInstance.HandleCallbacks();
#pragma warning restore CS0618

            Assert.AreEqual(1, callbackCount, "Callback should be invoked via root HandleCallbacks traversal");
            Assert.AreEqual(updatedValue, lastCallbackValue, "Callback should receive the updated value");
        }

        [UnityTest]
        public IEnumerator HandleCallbacks_DoesNotProcessUnparentedInstanceProperty()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var rootInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(rootInstance, "ViewModelInstance should exist");

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            // Standalone instance not added to a list and not parented to root.
            var standaloneInstance = itemViewModel.CreateInstance();
            Assert.IsNotNull(standaloneInstance, "Should be able to create standalone instance");

            var textProperty = standaloneInstance.GetStringProperty("text");
            Assert.IsNotNull(textProperty, "Text property should exist on standalone instance");

            int callbackCount = 0;
            textProperty.OnValueChanged += (_) => callbackCount++;

            textProperty.Value = "Legacy HandleCallbacks - Unparented Instance";

            // Root traversal should not reach an unrelated instance.
#pragma warning disable CS0618
            rootInstance.HandleCallbacks();
#pragma warning restore CS0618
            Assert.AreEqual(0, callbackCount, "Root HandleCallbacks should not invoke callbacks for an unparented instance");

            // But calling HandleCallbacks on the standalone instance should still work.
#pragma warning disable CS0618
            standaloneInstance.HandleCallbacks();
#pragma warning restore CS0618
            Assert.AreEqual(1, callbackCount, "Standalone instance HandleCallbacks should invoke its own callbacks");
        }

        [UnityTest]
        public IEnumerator PanelTick_ManualMode_ProcessesCallbacksAfterTick()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );
            // Disable auto ticking so callbacks won't be triggered unless we explicitly tick.
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Manual;

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);



            var rootInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(rootInstance, "ViewModelInstance should exist");

            var listProperty = rootInstance.GetListProperty("items");
            if (listProperty == null || listProperty.Count < 1)
            {
                Assert.Fail("No list items available in test asset");
                yield break;
            }

            var itemInstance = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(itemInstance, "Should be able to retrieve list item instance");

            var textProperty = itemInstance.GetStringProperty("text");
            Assert.IsNotNull(textProperty, "Text property should exist on list item instance");

            int callbackCount = 0;
            textProperty.OnValueChanged += (_) => callbackCount++;

            textProperty.Value = "Manual Tick Callback Test";

            // Wait a few frames without ticking; callback should not fire.
            yield return null;
            yield return null;
            Assert.AreEqual(0, callbackCount, "Callback should not be triggered while panel is not ticked in Manual mode");

            // Manually tick the panel. Tick() is queued and executed by the Orchestrator.
            m_panel.Tick(0.016f);
            yield return null;

            Assert.AreEqual(1, callbackCount, "Callback should be triggered after manual panel tick");
        }

        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator AsyncPanel_CapturesCallbacksAfterItsAdvance()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_db_list_test,
                asset => riveAsset = asset,
                () => Assert.Fail("Failed to load the data binding test asset")
            );

            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Manual;
            m_panel.ThreadingMode = ThreadingMode.BackgroundThread;

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var rootInstance = m_widget.StateMachineHandle.GetViewModelInstance();
            var itemInstance = rootInstance.GetListProperty("items").GetInstanceAt(0);
            var textProperty = itemInstance.GetStringProperty("text");
            int callbackCount = 0;
            string capturedValue = null;
            textProperty.Subscribe(value =>
            {
                callbackCount++;
                capturedValue = value;
            });
            textProperty.SetValue("Async callback");

            var started = new ManualResetEventSlim(false);
            var gate = new ManualResetEventSlim(false);
            ServerGate.Hold(started, gate);
            Assert.IsTrue(started.Wait(2000), "The producer should have picked the job up.");

            m_panel.Tick(0.016f);
            Orchestrator.Instance.RunTickPass();

            Assert.IsTrue(m_panel.HasAdvanceInFlight);
            Assert.IsTrue(PropertyCallbacksHub.Instance.ProducerCapturePending);
            Assert.AreEqual(0, callbackCount);

            gate.Set();
            m_panel.JoinAdvance();
            PropertyCallbacksHub.Instance.JoinProducerCapture();
            textProperty.SetValue("Newer value");
            var secondStarted = new ManualResetEventSlim(false);
            var secondGate = new ManualResetEventSlim(false);
            ServerGate.Hold(secondStarted, secondGate);

            try
            {
                Assert.IsTrue(secondStarted.Wait(2000), "The producer should be held before callbacks are flushed.");
                PropertyCallbacksHub.Instance.FlushCapturedCallbacks();

                Assert.AreEqual(1, callbackCount);
                Assert.AreEqual("Async callback", capturedValue,
                    "The callback should receive the value captured with the change, not a newer value.");
                Assert.IsTrue(ServerGate.StillHeld,
                    "Flushing captured callbacks should not wait for the producer.");
            }
            finally
            {
                secondGate.Set();
            }
        }

        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator ProducerCapture_SkipsInstanceDisposedAfterSnapshot()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_db_list_test,
                asset => riveAsset = asset,
                () => Assert.Fail("Failed to load the data binding test asset")
            );

            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Manual;
            PropertyCallbacksHub.Instance.JoinProducerCapture();
            PropertyCallbacksHub.Instance.FlushCapturedCallbacks();
            File riveFile = LoadAndTrackFile(riveAsset);
            var itemViewModel = riveFile.GetViewModelByName("TodoItem");
            Assert.IsNotNull(itemViewModel);

            var disposedInstance = itemViewModel.CreateInstance();
            var liveInstance = itemViewModel.CreateInstance();
            try
            {
                int liveCallbackCount = 0;
                var disposedProperty = disposedInstance.GetStringProperty("text");
                var liveProperty = liveInstance.GetStringProperty("text");
                disposedProperty.OnValueChanged += _ => { };
                liveProperty.OnValueChanged += _ => liveCallbackCount++;

                var started = new ManualResetEventSlim(false);
                var gate = new ManualResetEventSlim(false);
                ServerGate.Hold(started, gate);

                try
                {
                    Assert.IsTrue(started.Wait(2000));
                    disposedProperty.Value = "Disposed";
                    liveProperty.Value = "Still live";
                    PropertyCallbacksHub.Instance.SubmitProducerCapture();
                    Assert.IsTrue(PropertyCallbacksHub.Instance.ProducerCapturePending);
                    disposedInstance.Dispose();
                }
                finally
                {
                    gate.Set();
                }

                Assert.IsTrue(PropertyCallbacksHub.Instance.JoinProducerCapture());
                PropertyCallbacksHub.Instance.FlushCapturedCallbacks();
                Assert.AreEqual(1, liveCallbackCount);
            }
            finally
            {
                disposedInstance.Dispose();
                liveInstance.Dispose();
            }
        }

        [UnityTest]
        public IEnumerator Orchestrator_ProcessesUnparentedInstanceProperties()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(boundViewModelInstance, "ViewModelInstance should exist");

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            // We create an instance that is NOT parented/contained by the bound root instance.
            var standaloneInstance = itemViewModel.CreateInstance();
            Assert.IsNotNull(standaloneInstance, "Should be able to create standalone instance");

            var textProperty = standaloneInstance.GetStringProperty("text");
            if (textProperty == null)
            {
                Assert.Fail("No text property found in item view model for callback testing");
                yield break;
            }

            int callbackCount = 0;
            string lastCallbackValue = null;

            textProperty.OnValueChanged += (value) =>
            {
                callbackCount++;
                lastCallbackValue = value;
            };

            string updatedValue = "Updated Value On Unparented Instance";
            textProperty.Value = updatedValue;

            yield return null; // PumpAll is called by the main loop every frame by the Orchestrator

            Assert.AreEqual(1, callbackCount,
                "Callback should be processed even when instance is not parented to the bound root");
            Assert.AreEqual(updatedValue, lastCallbackValue,
                "Callback should receive correct value for unparented instance");
        }

        [UnityTest]
        public IEnumerator Orchestrator_ProcessesListItemCallbacks_WithoutParentTraversal()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(boundViewModelInstance, "ViewModelInstance should exist");

            var listProperty = boundViewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            Assert.GreaterOrEqual(listProperty.Count, 1, "Default list instance should have at least 1 item");

            var itemInstance = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(itemInstance, "Should be able to retrieve first item from list");

            var textProperty = itemInstance.GetStringProperty("text");
            if (textProperty == null)
            {
                Assert.Fail("No text property found in list item view model for callback testing");
                yield break;
            }

            int callbackCount = 0;
            textProperty.OnValueChanged += (_) => callbackCount++;

            textProperty.Value = "Updated Value On List Item";

            yield return null; // PumpAll is called by the main loop every frame by the Orchestrator

            Assert.AreEqual(1, callbackCount,
                "List item callback should be processed via PumpAll without relying on parent/child traversal");
        }

        [UnityTest]
        public IEnumerator ListProperty_RemoveAt_WithDuplicateInstance_DoesNotDetachCallbacksUntilLastOccurrenceRemoved()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(boundViewModelInstance, "ViewModelInstance should exist");

            var listProperty = boundViewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var duplicatedInstance = itemViewModel.CreateInstance();
            Assert.IsNotNull(duplicatedInstance, "Should be able to create new list item instance");

            var textProperty = duplicatedInstance.GetStringProperty("text");
            if (textProperty == null)
            {
                Assert.Fail("No text property found in list item view model for callback testing");
                yield break;
            }

            int callbackCount = 0;
            string lastCallbackValue = null;

            textProperty.OnValueChanged += (value) =>
            {
                callbackCount++;
                lastCallbackValue = value;
            };

            // Add the same instance twice.
            listProperty.Add(duplicatedInstance);
            listProperty.Add(duplicatedInstance);

            int secondOfTwoIndex = listProperty.Count - 1;
            int firstOfTwoIndex = listProperty.Count - 2;
            Assert.GreaterOrEqual(firstOfTwoIndex, 0, "List should contain the duplicated instance twice");
            Assert.AreSame(duplicatedInstance, listProperty.GetInstanceAt(firstOfTwoIndex), "First duplicated entry should match the instance");
            Assert.AreSame(duplicatedInstance, listProperty.GetInstanceAt(secondOfTwoIndex), "Second duplicated entry should match the instance");

            // Remove only one occurrence (by index). Callbacks should still be processed via root HandleCallbacks,
            // since the instance is still present in the list once.
            listProperty.RemoveAt(firstOfTwoIndex);

            callbackCount = 0;
            lastCallbackValue = null;

            string valueAfterRemovingOne = "Value After Removing One Occurrence";
            textProperty.Value = valueAfterRemovingOne;
            yield return null;

            Assert.AreEqual(1, callbackCount,
                "Callback should still be triggered after removing only one duplicate occurrence by index");
            Assert.AreEqual(valueAfterRemovingOne, lastCallbackValue,
                "Callback should receive correct value after removing one duplicate occurrence");
        }

        [UnityTest]
        public IEnumerator ListProperty_RemoveAt_LastOccurrence_DoesNotPreventCallbacks_WhenStillSubscribed()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(boundViewModelInstance, "ViewModelInstance should exist");

            var listProperty = boundViewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var instance = itemViewModel.CreateInstance();
            Assert.IsNotNull(instance, "Should be able to create new list item instance");

            var textProperty = instance.GetStringProperty("text");
            if (textProperty == null)
            {
                Assert.Fail("No text property found in list item view model for callback testing");
                yield break;
            }

            int callbackCount = 0;
            textProperty.OnValueChanged += (_) => callbackCount++;

            listProperty.Add(instance);
            int index = listProperty.Count - 1;
            Assert.AreSame(instance, listProperty.GetInstanceAt(index), "Added instance should be retrievable from list");

            // Remove the only occurrence. This must not prevent callbacks from firing if we're still subscribed,
            // since callbacks are pumped by the global hub rather than by parent/child traversal.
            listProperty.RemoveAt(index);

            callbackCount = 0;
            textProperty.Value = "Value After Removing Last Occurrence";
            yield return null; // PumpAll is called by the main loop every frame by the Orchestrator

            Assert.AreEqual(1, callbackCount,
                "Callback should still be triggered when subscribed, even after removing the last occurrence from the list");
        }

        [UnityTest]
        public IEnumerator ListProperty_Clear_RemovesAllInstances()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            m_widget.BindingMode = RiveWidget.DataBindingMode.Manual;
            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.Artboard.DefaultViewModel?.CreateInstance();
            if (viewModelInstance == null)
            {
                Assert.Fail("Failed to create view model instance from default artboard");
                yield break;
            }

            m_widget.StateMachine.BindViewModelInstance(viewModelInstance);

            var listProperty = viewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            Assert.AreEqual(0, listProperty.Count, "List should start empty");

            var instance1 = itemViewModel.CreateInstance();
            var instance2 = itemViewModel.CreateInstance();
            var instance3 = itemViewModel.CreateInstance();

            listProperty.Add(instance1);
            listProperty.Add(instance2);
            listProperty.Add(instance3);

            Assert.AreEqual(3, listProperty.Count, "List should have 3 items after adding");

            listProperty.Clear();

            Assert.AreEqual(0, listProperty.Count, "List should be empty after Clear");
        }

        [UnityTest]
        public IEnumerator ListProperty_Clear_OnEmptyList_DoesNotError()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            m_widget.BindingMode = RiveWidget.DataBindingMode.Manual;
            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.Artboard.DefaultViewModel?.CreateInstance();
            if (viewModelInstance == null)
            {
                Assert.Fail("Failed to create view model instance from default artboard");
                yield break;
            }

            m_widget.StateMachine.BindViewModelInstance(viewModelInstance);

            var listProperty = viewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            Assert.AreEqual(0, listProperty.Count, "List should start empty");

            mockLogger.Clear();
            listProperty.Clear();

            Assert.AreEqual(0, listProperty.Count, "List should still be empty after Clear on empty list");
            Assert.AreEqual(0, mockLogger.LoggedErrors.Count, "Clear on empty list should not log errors");
        }

        [UnityTest]
        public IEnumerator ListProperty_Clear_TriggersOnChangedCallback()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(boundViewModelInstance, "ViewModelInstance should exist");

            var listProperty = boundViewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            listProperty.Add(itemViewModel.CreateInstance());
            listProperty.Add(itemViewModel.CreateInstance());
            yield return null;

            int changeCallbackCount = 0;
            listProperty.OnChanged += () => changeCallbackCount++;

            listProperty.Clear();
            yield return null;

            Assert.AreEqual(0, listProperty.Count, "List should be empty after Clear");
            Assert.GreaterOrEqual(changeCallbackCount, 1, "OnChanged should be triggered when clearing list");
        }

        [UnityTest]
        public IEnumerator ListProperty_Clear_AllowsReadingInstances()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            m_widget.BindingMode = RiveWidget.DataBindingMode.Manual;
            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.Artboard.DefaultViewModel?.CreateInstance();
            if (viewModelInstance == null)
            {
                Assert.Fail("Failed to create view model instance from default artboard");
                yield break;
            }

            m_widget.StateMachine.BindViewModelInstance(viewModelInstance);

            var listProperty = viewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var instance1 = itemViewModel.CreateInstance();
            var instance2 = itemViewModel.CreateInstance();

            listProperty.Add(instance1);
            listProperty.Add(instance2);
            Assert.AreEqual(2, listProperty.Count, "List should have 2 items");

            listProperty.Clear();
            Assert.AreEqual(0, listProperty.Count, "List should be empty after Clear");

            var instance3 = itemViewModel.CreateInstance();
            listProperty.Add(instance3);
            Assert.AreEqual(1, listProperty.Count, "List should have 1 item after re-adding");

            var retrievedInstance = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(retrievedInstance, "Should be able to retrieve instance after clear and re-add");
            Assert.AreSame(instance3, retrievedInstance, "Retrieved instance should be the newly added one");
        }

        [UnityTest]
        public IEnumerator ListProperty_Clear_DetachesParentChildRelationships()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            m_widget.BindingMode = RiveWidget.DataBindingMode.Manual;
            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.Artboard.DefaultViewModel?.CreateInstance();
            if (viewModelInstance == null)
            {
                Assert.Fail("Failed to create view model instance from default artboard");
                yield break;
            }

            m_widget.StateMachine.BindViewModelInstance(viewModelInstance);

            var listProperty = viewModelInstance.GetListProperty("items");
            if (listProperty == null)
            {
                Assert.Fail("No list property found in test asset");
                yield break;
            }

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for list testing");
                yield break;
            }

            var instance1 = itemViewModel.CreateInstance();
            var instance2 = itemViewModel.CreateInstance();

            var textProp1 = instance1.GetStringProperty("text");
            var textProp2 = instance2.GetStringProperty("text");
            if (textProp1 == null || textProp2 == null)
            {
                Assert.Fail("No text property found in list item view model");
                yield break;
            }

            int callback1Count = 0;
            int callback2Count = 0;
            textProp1.OnValueChanged += (_) => callback1Count++;
            textProp2.OnValueChanged += (_) => callback2Count++;

            listProperty.Add(instance1);
            listProperty.Add(instance2);
            Assert.AreEqual(2, listProperty.Count, "List should have 2 items");

            listProperty.Clear();
            Assert.AreEqual(0, listProperty.Count, "List should be empty after Clear");

            callback1Count = 0;
            callback2Count = 0;
            textProp1.Value = "After Clear 1";
            textProp2.Value = "After Clear 2";
            yield return null;

            Assert.AreEqual(1, callback1Count,
                "Callback should still fire for directly subscribed property after Clear");
            Assert.AreEqual(1, callback2Count,
                "Callback should still fire for directly subscribed property after Clear");
        }

        [UnityTest]
        public IEnumerator Orchestrator_WhenUnsubscribed_DoesNotInvokeCallback()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var boundViewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(boundViewModelInstance, "ViewModelInstance should exist");

            var listProperty = boundViewModelInstance.GetListProperty("items");
            if (listProperty == null || listProperty.Count < 1)
            {
                Assert.Fail("No list items available in test asset");
                yield break;
            }

            var itemInstance = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(itemInstance, "Should be able to retrieve list item instance");

            var textProperty = itemInstance.GetStringProperty("text");
            Assert.IsNotNull(textProperty, "Text property should exist on list item instance");

            int callbackCount = 0;
            Action<string> handler = (_) => callbackCount++;

            textProperty.OnValueChanged += handler;
            textProperty.OnValueChanged -= handler;

            textProperty.Value = "Value After Unsubscribe";
            yield return null; // PumpAll is called by the main loop every frame by the Orchestrator

            Assert.AreEqual(0, callbackCount, "Callback should not be invoked after unsubscribing");
        }

#if UNITY_EDITOR

        private IEnumerator ForceGCAndWaitForFinalizers()
        {
            for (int i = 0; i < 10; i++)
            {
                GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true);
                GC.WaitForPendingFinalizers();
                yield return null;
            }
        }

        [NeedsManagedThreads]
        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator PropertyCallbacksHub_CaptureChanges_DoesNotThrow_WhenRegistrationsChangeConcurrently()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found for callback capture race test");
                yield break;
            }

            // Create instances and subscribe so they are registered with the hub.
            var instances = new List<ViewModelInstance>();
            var properties = new List<ViewModelInstanceStringProperty>();

            for (int i = 0; i < 64; i++)
            {
                var instance = itemViewModel.CreateInstance();
                var textProperty = instance.GetStringProperty("text");
                textProperty.OnValueChanged += _ => { };
                instances.Add(instance);
                properties.Add(textProperty);
            }

            // Background thread: continuously unregister/re-register properties
            // while the main thread calls CaptureChanges.
            using var cancellationTokenSource = new CancellationTokenSource();
            Exception backgroundException = null;

            var worker = new Thread(() =>
            {
                try
                {
                    while (!cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        for (int i = 0; i < properties.Count && !cancellationTokenSource.Token.IsCancellationRequested; i++)
                        {
                            PropertyCallbacksHub.Instance.Unregister(properties[i]);
                            PropertyCallbacksHub.Instance.Register(properties[i]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    backgroundException = ex;
                }
            });
            worker.IsBackground = true;
            worker.Start();

            Exception captureException = null;
            for (int i = 0; i < 4000; i++)
            {
                try
                {
                    PropertyCallbacksHub.Instance.CaptureChanges();
                }
                catch (Exception ex)
                {
                    captureException = ex;
                    break;
                }
            }

            cancellationTokenSource.Cancel();
            worker.Join();

            foreach (var instance in instances)
            {
                instance.Dispose();
            }

            Assert.IsNull(backgroundException, $"Background thread threw: {backgroundException}");
            Assert.IsNull(captureException, $"CaptureChanges threw during concurrent registration changes: {captureException}");
        }

        [UnityTest]
        public IEnumerator PropertyCallbacksHub_KeepsSubscribedPropertyAlive_WhenNoExternalReferenceExists()
        {
            string testAssetPath = TestAssetReferences.riv_asset_databinding_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var vmInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(vmInstance, "ViewModelInstance should exist");

            CallbackCounter callbackCounter = new CallbackCounter();

            // Subscribe without keeping a reference to the property
            SubscribeWithoutKeepingReference(vmInstance, callbackCounter, "name");

            // Force GC, the property should survive because the VMI keeps subscribed properties alive.
            yield return ForceGCAndWaitForFinalizers();

            // Change the value through a fresh GetStringProperty call.
            var prop = vmInstance.GetStringProperty("name");
            Assert.IsNotNull(prop, "Property should still be retrievable after GC");
            prop.Value = "after GC";

            yield return null;

            Assert.AreEqual(1, callbackCounter.Count,
                "Callback should still fire after GC because the VMI keeps subscribed properties alive");
        }

        [UnityTest]
        public IEnumerator PropertyCallbacksHub_ReleasesProperties_WhenViewModelInstanceIsDisposed()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var itemViewModel = m_widget.File.GetViewModelByName("TodoItem");
            if (itemViewModel == null)
            {
                Assert.Fail("No item view model found");
                yield break;
            }

            int callbackCount = 0;

            // Create a standalone instance, subscribe without keeping a property reference,
            // then dispose the instance.
            var instance = itemViewModel.CreateInstance();
            var textProperty = instance.GetStringProperty("text");
            Assert.IsNotNull(textProperty, "Text property should exist");

            textProperty.OnValueChanged += _ => callbackCount++;
            textProperty.Value = "before dispose";
            yield return null;

            Assert.AreEqual(1, callbackCount, "Callback should fire before disposal");

            instance.Dispose();

            // After disposal the hub should have released the property.
            // Verify by creating a new instance that can reuse the same native pointer.
            // If the hub still held the old property, CaptureChanges would process a stale entry.
            callbackCount = 0;
            PropertyCallbacksHub.Instance.CaptureChanges();
            PropertyCallbacksHub.Instance.FlushCapturedCallbacks();

            Assert.AreEqual(0, callbackCount,
                "Callback should not fire after the owning ViewModelInstance is disposed");
        }

        [UnityTest]
        public IEnumerator PropertyCallbacksHub_PrunesDeadEntries_WhenViewModelInstanceIsCollected()
        {
            string testAssetPath = TestAssetReferences.riv_db_list_test;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            CallbackCounter callbackCounter = new CallbackCounter();

            // Create a standalone instance and subscribe inside a no-inlining helper
            // so both the instance and property become unreachable after return.
            CreateStandaloneInstanceAndSubscribe(m_widget.File, callbackCounter);

            // Force GC so the instance and its owned properties are collected.
            // The hub holds only weak references, so its entries become dead.
            yield return ForceGCAndWaitForFinalizers();
            yield return null;

            // CaptureChanges should lazily prune the dead weak references
            // and not process any stale callbacks.
            PropertyCallbacksHub.Instance.CaptureChanges();
            PropertyCallbacksHub.Instance.FlushCapturedCallbacks();

            Assert.AreEqual(0, callbackCounter.Count,
                "Callback should not fire after the owning ViewModelInstance is collected");
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private void CreateStandaloneInstanceAndSubscribe(File riveFile, CallbackCounter counter)
        {
            var itemViewModel = riveFile.GetViewModelByName("TodoItem");
            Assert.IsNotNull(itemViewModel, "TodoItem view model should exist");
            var instance = itemViewModel.CreateInstance();
            var textProperty = instance.GetStringProperty("text");
            Assert.IsNotNull(textProperty, "Text property should exist");
            textProperty.OnValueChanged += _ => counter.Increment();
        }

        // Helper to ensure the instance and property go out of scope.
        // Using [MethodImpl(NoInlining)] prevents the JIT from extending local lifetimes.
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private void SubscribeWithoutKeepingReference(ViewModelInstance vm, CallbackCounter callbackCounter, string propertyName)
        {
            var textProperty = vm.GetStringProperty(propertyName);
            Assert.IsNotNull(textProperty, "Text property should exist");
            textProperty.OnValueChanged += _ => callbackCounter.Increment();
        }

        private class CallbackCounter
        {
            public int Count { get; private set; }

            public void Increment()
            {
                Count++;
            }
        }
#endif
        [UnityTest]
        public IEnumerator PropertyCache_ReturnsSameInstance()
        {
            List<DataBindingTestAsset> testAssetsWithStringProperties = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            foreach (var testAsset in testAssetsWithStringProperties)
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Get a string property to test caching

                string propName = GetPropertyInfoOfType(testAsset, ViewModelDataType.String).FirstOrDefault()?.Name;
                Assert.IsNotNull(propName, $"String property name should not be null in {testAsset.addressableAssetPath}");

                // Get the same property twice
                var prop1 = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(propName);
                var prop2 = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(propName);

                Assert.IsNotNull(prop1, $"Property '{propName}' should exist in {testAsset.addressableAssetPath}");
                Assert.IsNotNull(prop2, $"Property '{propName}' should exist on second retrieval in {testAsset.addressableAssetPath}");
                Assert.AreSame(prop1, prop2,
                    $"Both property references should be the same instance in {testAsset.addressableAssetPath}");

            }
        }

        private const int kRaceThreads = 8;
        private const int kRaceRounds = 50;

        // Runs the work on several threads released together, and returns what each got.
        private static List<T> RaceOnThreads<T>(Func<T> work)
        {
            return RaceOnThreads(() => 0, _ => work());
        }

        // Each thread prepares first, then they all do the work together. For when
        // the preparation goes through the producer, which would stagger them.
        private static List<T> RaceOnThreads<TPrepared, T>(Func<TPrepared> prepare, Func<TPrepared, T> work)
        {
            var results = new T[kRaceThreads];
            var errors = new Exception[kRaceThreads];
            using (var start = new Barrier(kRaceThreads))
            {
                var threads = new Thread[kRaceThreads];
                for (int i = 0; i < kRaceThreads; i++)
                {
                    int index = i;
                    threads[i] = new Thread(() =>
                    {
                        try
                        {
                            TPrepared prepared = prepare();
                            start.SignalAndWait();
                            results[index] = work(prepared);
                        }
                        catch (Exception e)
                        {
                            errors[index] = e;
                        }
                    });
                    threads[i].Start();
                }
                foreach (var thread in threads)
                {
                    thread.Join();
                }
            }
            foreach (var error in errors)
            {
                if (error != null)
                {
                    throw error;
                }
            }
            return new List<T>(results);
        }

        private IEnumerator LoadDataBindingFile(Action<File> onLoaded)
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load the data binding asset."));
            onLoaded(LoadAndTrackFile(riveAsset));
        }

        [NeedsManagedThreads]
        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator PropertyCache_ConcurrentGetsGiveTheSameObject()
        {
            File riveFile = null;
            yield return LoadDataBindingFile(f => riveFile = f);

            ViewModel viewModel = null;
            string numberName = null;
            foreach (ViewModel candidate in riveFile.ViewModels)
            {
                numberName = candidate.Properties.FirstOrDefault(p => p.Type == ViewModelDataType.Number).Name;
                if (numberName != null)
                {
                    viewModel = candidate;
                    break;
                }
            }
            Assert.IsNotNull(viewModel, "The file should have a view model with a number property.");

            for (int round = 0; round < kRaceRounds; round++)
            {
                ViewModelInstance instance = viewModel.CreateInstance();
                List<ViewModelInstanceNumberProperty> got = RaceOnThreads(() => instance.GetNumberProperty(numberName));

                Assert.IsNotNull(got[0]);
                foreach (var property in got)
                {
                    Assert.AreSame(got[0], property, "Every thread should get the same property object.");
                }
                instance.Dispose();
            }
        }

        [NeedsManagedThreads]
        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator InstanceCache_ConcurrentFetchesGiveOneLiveWrapper()
        {
            File riveFile = null;
            yield return LoadDataBindingFile(f => riveFile = f);

            ViewModel viewModel = null;
            string nestedName = null;
            foreach (ViewModel candidate in riveFile.ViewModels)
            {
                nestedName = candidate.Properties.FirstOrDefault(p => p.Type == ViewModelDataType.ViewModel).Name;
                if (nestedName != null)
                {
                    viewModel = candidate;
                    break;
                }
            }
            Assert.IsNotNull(viewModel, "The file should have a view model with a nested view model.");

            // Each call hands back a fresh native count for the same nested instance.
            var fetchNested = typeof(ViewModelInstance).GetMethod(
                "GetViewModelInstanceViewModelProperty",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Assert.IsNotNull(fetchNested);
            var parentsField = typeof(ViewModelInstance).GetField(
                "m_parents",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(parentsField);

            for (int round = 0; round < kRaceRounds; round++)
            {
                ViewModelInstance root = viewModel.CreateInstance();
                List<ViewModelInstance> got = RaceOnThreads(
                    () => (NativeViewModelInstanceHandle)fetchNested.Invoke(null, new object[] { root.NativeHandle, nestedName }),
                    handle => ViewModelInstance.GetOrCreateFromHandle(handle, riveFile, root));

                Assert.IsNotNull(got[0]);
                foreach (var wrapper in got)
                {
                    Assert.AreSame(got[0], wrapper, "Every thread should get the same wrapper.");
                    Assert.IsFalse(wrapper.IsDisposed, "No thread should get a disposed wrapper.");
                }
                Assert.AreEqual(1, ((System.Collections.ICollection)parentsField.GetValue(got[0])).Count,
                    "The parent should be registered once.");

                // The extra counts are released on the producer.
                CommandTransport.Barrier();
#if UNITY_EDITOR
                int countAfterRace = got[0].DebugNativeRefCount;
#endif

                got[0].Dispose();
#if UNITY_EDITOR
                // Native ref counts are only readable in the editor.
                CommandTransport.Barrier();
                ViewModelInstance single = ViewModelInstance.GetOrCreateFromHandle(
                    (NativeViewModelInstanceHandle)fetchNested.Invoke(null, new object[] { root.NativeHandle, nestedName }), riveFile);
                Assert.AreEqual(single.DebugNativeRefCount, countAfterRace,
                    "Racing fetches should hold the same native count as one fetch.");
                single.Dispose();
#endif
                root.Dispose();
            }
        }

        [NeedsManagedThreads]
        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator InstanceParents_ConcurrentAddsAreAllKept()
        {
            File riveFile = null;
            yield return LoadDataBindingFile(f => riveFile = f);

            ViewModel viewModel = riveFile.ViewModels.First(v => v.Properties.Any(p => p.Type == ViewModelDataType.ViewModel));
            string nestedName = viewModel.Properties.First(p => p.Type == ViewModelDataType.ViewModel).Name;
            var parentsField = typeof(ViewModelInstance).GetField(
                "m_parents",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            for (int round = 0; round < kRaceRounds; round++)
            {
                var parents = new List<ViewModelInstance>();
                for (int i = 0; i < kRaceThreads; i++)
                {
                    parents.Add(viewModel.CreateInstance());
                }
                ViewModelInstance child = parents[0].GetViewModelInstanceProperty(nestedName);
                int next = -1;

                RaceOnThreads(() =>
                {
                    child.AddParent(parents[Interlocked.Increment(ref next)]);
                    return 0;
                });

                Assert.AreEqual(kRaceThreads, ((System.Collections.ICollection)parentsField.GetValue(child)).Count,
                    "Every parent added at once should be kept, once each.");

                foreach (var parent in parents)
                {
                    parent.Dispose();
                }
            }
        }

        [NeedsManagedThreads]
        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator NestedReplace_ConcurrentReplacesLeaveTheGraphMatchingNative()
        {
            File riveFile = null;
            yield return LoadDataBindingFile(f => riveFile = f);

            ViewModel viewModel = riveFile.ViewModels.First(v => v.Properties.Any(p => p.Type == ViewModelDataType.ViewModel));
            string nestedName = viewModel.Properties.First(p => p.Type == ViewModelDataType.ViewModel).Name;
            var fetchNested = typeof(ViewModelInstance).GetMethod(
                "GetViewModelInstanceViewModelProperty",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

            for (int round = 0; round < kRaceRounds; round++)
            {
                ViewModelInstance root = viewModel.CreateInstance();
                ViewModel nestedViewModel = riveFile.GetViewModelByName(root.GetViewModelInstanceProperty(nestedName).ViewModelName);
                var candidates = new List<ViewModelInstance>();
                for (int i = 0; i < kRaceThreads; i++)
                {
                    candidates.Add(nestedViewModel.CreateInstance());
                }
                int next = -1;

                RaceOnThreads(() =>
                {
                    root.SetViewModelInstance(nestedName, candidates[Interlocked.Increment(ref next)]);
                    return 0;
                });

                ViewModelInstance inGraph = root.GetViewModelInstanceProperty(nestedName);
                ViewModelInstance inNative = ViewModelInstance.GetOrCreateFromHandle(
                    (NativeViewModelInstanceHandle)fetchNested.Invoke(null, new object[] { root.NativeHandle, nestedName }), riveFile);
                Assert.AreSame(inNative, inGraph, "The cached nested instance should be the one native holds.");

                foreach (var candidate in candidates)
                {
                    candidate.Dispose();
                }
                root.Dispose();
            }
        }

        [NeedsManagedThreads]
        [NeedsRiveThread]
        [UnityTest]
        public IEnumerator ListProperty_ConcurrentAddsAndClearKeepTrackingMatchingNative()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_db_list_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load the list asset."));
            File riveFile = LoadAndTrackFile(riveAsset);

            ViewModel ownerViewModel = riveFile.ViewModels.First(v => v.Properties.Any(p => p.Type == ViewModelDataType.List && p.Name == "items"));
            ViewModel itemViewModel = riveFile.GetViewModelByName("TodoItem");
            var trackedField = typeof(ViewModelInstanceListProperty).GetField(
                "m_trackedInstances",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            for (int round = 0; round < kRaceRounds; round++)
            {
                ViewModelInstance owner = ownerViewModel.CreateInstance();
                ViewModelInstanceListProperty list = owner.GetListProperty("items");
                list.Clear();
                var items = new List<ViewModelInstance>();
                for (int i = 0; i < kRaceThreads; i++)
                {
                    items.Add(itemViewModel.CreateInstance());
                }
                int next = -1;

                RaceOnThreads(() =>
                {
                    int index = Interlocked.Increment(ref next);
                    if (index == kRaceThreads / 2)
                    {
                        list.Clear();
                    }
                    else
                    {
                        list.Add(items[index]);
                    }
                    return 0;
                });

                int tracked = ((HashSet<ViewModelInstance>)trackedField.GetValue(list)).Count;
                Assert.AreEqual(list.Count, tracked, "Tracking should match what native holds.");

                foreach (var item in items)
                {
                    item.Dispose();
                }
                owner.Dispose();
            }
        }

        [UnityTest]
        public IEnumerator PropertyCache_NestedPathAndNestedInstanceGiveTheSameObject()
        {
            DataBindingTestAsset testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var root = m_widget.StateMachine.ViewModelInstance;
            string nestedKey = testAsset.testPropertyValuesToSet.Keys.First(k => k.Contains("/"));
            string[] parts = nestedKey.Split('/');
            Type propertyType = testAsset.testPropertyValuesToSet[nestedKey].PropertyType;

            var getProperty = typeof(ViewModelInstance).GetMethod(nameof(ViewModelInstance.GetProperty)).MakeGenericMethod(propertyType);
            object viaPath = getProperty.Invoke(root, new object[] { nestedKey });
            object viaNested = getProperty.Invoke(root.GetViewModelInstanceProperty(parts[0]), new object[] { parts[1] });

            Assert.IsNotNull(viaPath, $"'{nestedKey}' should resolve.");
            Assert.AreSame(viaPath, viaNested, "A path and the nested instance should give the same property.");
        }

        [UnityTest]
        public IEnumerator MultipleCallbacks_AreAllTriggered()
        {
            List<DataBindingTestAsset> testAssetsWithStringProperties = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            foreach (var testAsset in testAssetsWithStringProperties)
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Get a string property to test multiple callbacks
                string propName = GetPropertyInfoOfType(testAsset, ViewModelDataType.String).FirstOrDefault()?.Name;
                Assert.IsNotNull(propName, $"String property name should not be null in {testAsset.addressableAssetPath}");
                var stringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(propName);
                Assert.IsNotNull(stringProp, $"String property '{propName}' should exist in {testAsset.addressableAssetPath}");

                int callbackCount1 = 0;
                int callbackCount2 = 0;
                string expectedValue = "Multiple Callbacks Test";

                // Add multiple callbacks
                stringProp.OnValueChanged += (value) =>
                {
                    callbackCount1++;
                    Assert.AreEqual(expectedValue, value);
                    Assert.AreEqual(expectedValue, stringProp.Value);
                };

                stringProp.OnValueChanged += (value) =>
                {
                    callbackCount2++;
                    Assert.AreEqual(expectedValue, value);
                    Assert.AreEqual(expectedValue, stringProp.Value);
                };

                stringProp.Value = expectedValue;

                // Process callbacks
                yield return null;

                Assert.AreEqual(1, callbackCount1,
                    $"First callback should have been triggered once for property '{propName}' in {testAsset.addressableAssetPath}");
                Assert.AreEqual(1, callbackCount2,
                    $"Second callback should have been triggered once for property '{propName}' in {testAsset.addressableAssetPath}");

            }
        }



        [UnityTest]
        public IEnumerator NestedViewModelProperties_CanBeAccessedAndModified()
        {

            List<DataBindingTestAsset> testAssetsWithNestedViewModels = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();

            Assert.Greater(testAssetsWithNestedViewModels.Count, 0,
                "At least one test asset should have nested view models defined");

            foreach (var testAsset in testAssetsWithNestedViewModels)
            {

                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Get a nested view model to test
                string nestedModelName = testAsset.expectedViewModelsInFile[0].Properties
                    .FirstOrDefault(p => p.Type == ViewModelDataType.ViewModel)?.Name;

                Assert.IsNotNull(nestedModelName, $"Nested view model name should not be null in {testAsset.addressableAssetPath}");
                var nestedViewModel = viewModelInstance.GetProperty<ViewModelInstance>(nestedModelName);
                Assert.IsNotNull(nestedViewModel,
                    $"Nested view model '{nestedModelName}' should exist in {testAsset.addressableAssetPath}");

                // Find a nested property to test
                string nestedPropertyKey = null;
                foreach (var key in testAsset.testPropertyValuesToSet.Keys)
                {
                    if (key.Contains("/"))
                    {
                        nestedPropertyKey = key;
                        break;
                    }
                }

                // Skip if no nested property found to test
                if (nestedPropertyKey == null)
                {
                    Debug.LogWarning($"No test property found for nested view model '{nestedModelName}' in {testAsset.addressableAssetPath}");
                    yield return null;
                    continue;
                }

                // Get the property name
                string propertyName = nestedPropertyKey.Split('/')[1];

                // Test string property in nested view model
                if (testAsset.testPropertyValuesToSet[nestedPropertyKey].PropertyType == typeof(ViewModelInstanceStringProperty))
                {
                    var stringProp = nestedViewModel.GetProperty<ViewModelInstanceStringProperty>(propertyName);
                    Assert.IsNotNull(stringProp,
                        $"String property '{propertyName}' should exist in nested view model '{nestedModelName}' in {testAsset.addressableAssetPath}");
                    string stringValue = testAsset.testPropertyValuesToSet[nestedPropertyKey].ValueToSet as string;
                    // Set and verify value
                    stringProp.Value = stringValue;
                    Assert.AreEqual(stringValue, stringProp.Value,
                        $"Nested property '{nestedPropertyKey}' value should be '{stringValue}' in {testAsset.addressableAssetPath}");

                    // Test callback
                    bool callbackTriggered = false;
                    stringProp.OnValueChanged += (value) =>
                    {
                        callbackTriggered = true;
                        var expectedValue = stringValue + " Updated";
                        Assert.AreEqual(expectedValue, value);
                        Assert.AreEqual(expectedValue, stringProp.Value);
                    };

                    // Update value
                    stringProp.Value = stringValue + " Updated";

                    // Process callbacks
                    yield return null; // PumpAll is called by the main loop every frame by the Orchestrator

                    // Assert callback was triggered
                    Assert.IsTrue(callbackTriggered,
                        $"Callback should have been triggered for nested property '{nestedPropertyKey}' in {testAsset.addressableAssetPath}");
                }

            }
        }

        [UnityTest]
        public IEnumerator UnsubscribingCallbacks_StopsNotifications()
        {

            List<DataBindingTestAsset> testAssetsWithStringProperties = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test).ToList();
            Assert.Greater(testAssetsWithStringProperties.Count, 0,
                "At least one test asset should have string properties defined");

            foreach (var testAsset in testAssetsWithStringProperties)
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Get a string property to test callback unsubscription
                string propName = GetPropertyInfoOfType(testAsset, ViewModelDataType.String).FirstOrDefault()?.Name;
                Assert.IsNotNull(propName, $"String property name should not be null in {testAsset.addressableAssetPath}");

                var stringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(propName);
                Assert.IsNotNull(stringProp, $"String property '{propName}' should exist in {testAsset.addressableAssetPath}");

                int callbackCount = 0;
                Action<string> callback = (value) =>
                {
                    callbackCount++;
                };

                stringProp.OnValueChanged += callback;

                // Set value and process callbacks
                stringProp.Value = "First Update";
                yield return null;

                Assert.AreEqual(1, callbackCount,
                    $"Callback should have been triggered once for property '{propName}' in {testAsset.addressableAssetPath}");

                // Remove callback
                stringProp.OnValueChanged -= callback;

                // Set value again and process callbacks
                stringProp.Value = "Second Update";
                yield return null;

                // Assert callback was not triggered again
                Assert.AreEqual(1, callbackCount,
                    $"Callback should not have been triggered after unsubscribing for property '{propName}' in {testAsset.addressableAssetPath}");


            }
        }

        [UnityTest]
        public IEnumerator InvalidPropertyAccess_ReturnsNullAndLogsWarning()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);


                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                mockLogger.Clear();

                var nonExistentProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>("nonExistentProperty");

                Assert.IsNull(nonExistentProp,
                    $"Non-existent property should return null in {testAsset.addressableAssetPath}");
                Assert.IsTrue(mockLogger.AnyLogTypeContains("Property not found"),
                    $"Warning should be logged when accessing non-existent property in {testAsset.addressableAssetPath}");


            }
        }


        [UnityTest]
        public IEnumerator NestedViewModelInstance_CanBeReplaced()
        {
            DataBindingTestAsset testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

            string nestedModelPropertyName = "favDrink";

            var originalNestedViewModelInstance = viewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);
            Assert.IsNotNull(originalNestedViewModelInstance,
                $"Nested view model '{nestedModelPropertyName}' should exist in {testAsset.addressableAssetPath}");

            string nestedViewModelTypeName = "DrinkViewModel";

            var viewModelType = m_widget.File.GetViewModelByName(nestedViewModelTypeName);
            Assert.IsNotNull(viewModelType,
                $"View model type '{nestedViewModelTypeName}' should exist in the file");

            var newNestedViewModelInstance = viewModelType.CreateInstance();
            Assert.IsNotNull(newNestedViewModelInstance,
                $"Should be able to create a new instance of '{nestedViewModelTypeName}'");

            // The name property for the drink view model
            string testPropertyName = "name";

            // Set a value on the original instance
            var originalStringProp = originalNestedViewModelInstance.GetProperty<ViewModelInstanceStringProperty>(testPropertyName);
            Assert.IsNotNull(originalStringProp, $"String property '{testPropertyName}' should exist in nested view model");
            string originalValue = "Original Drink";
            originalStringProp.Value = originalValue;
            Assert.AreEqual(originalValue, originalStringProp.Value,
                $"Original property value should be set correctly");

            // Set a different value on the new instance
            var newStringProp = newNestedViewModelInstance.GetProperty<ViewModelInstanceStringProperty>(testPropertyName);
            Assert.IsNotNull(newStringProp, $"String property '{testPropertyName}' should exist in new nested view model");
            string newValue = "New Drink";
            newStringProp.Value = newValue;
            Assert.AreEqual(newValue, newStringProp.Value,
                $"New property value should be set correctly");

            // Replace the nested view model with the new instance
            mockLogger.Clear();

            viewModelInstance.SetViewModelInstance(nestedModelPropertyName, newNestedViewModelInstance);

            var replacedViewModel = viewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);
            Assert.IsNotNull(replacedViewModel,
                $"Replaced view model should not be null");

            var replacedStringProp = replacedViewModel.GetProperty<ViewModelInstanceStringProperty>(testPropertyName);
            Assert.AreEqual(newValue, replacedStringProp.Value,
                $"After replacement, property value should match new instance value");

            Assert.AreEqual(0, mockLogger.LoggedErrors.Count,
                $"No errors should be logged during successful replacement in {testAsset.addressableAssetPath} . Logged errors: {string.Join(", ", mockLogger.LoggedErrors)}");


            // Let's also try to fetch the property from the top level view model instance just to make sure it works with nested paths
            var topLevelStringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>($"{nestedModelPropertyName}/{testPropertyName}");

            Assert.IsNotNull(topLevelStringProp, $"Top-level property '{nestedModelPropertyName}/{testPropertyName}' should exist in {testAsset.addressableAssetPath}");

            Assert.AreEqual(newValue, topLevelStringProp.Value,
                $"Top-level property value should match new instance value");

            // Test with invalid vm property path, we want to make sure it also doesn't crash the app 
            mockLogger.Clear();
            viewModelInstance.SetViewModelInstance("nonExistentPath", newNestedViewModelInstance);
            Assert.Greater(mockLogger.LoggedErrors.Count, 0,
                $"An error should be logged when replacing with an invalid path");

            // Same thing with passing a null instance
            mockLogger.Clear();
            viewModelInstance.SetViewModelInstance(nestedModelPropertyName, null);
            Assert.Greater(mockLogger.LoggedErrors.Count, 0,
                $"An error should be logged when replacing with a null instance");

            // Replace with an instance of a different view model type. A DrinkViewModel property takes a PersonViewModel instance too
            var differentViewModelType = m_widget.File.GetViewModelByName("PersonViewModel");
            Assert.IsNotNull(differentViewModelType,
                $"Different view model type should exist in the file");

            var differentNestedViewModelInstance = differentViewModelType.CreateInstance();
            Assert.IsNotNull(differentNestedViewModelInstance,
                $"Should be able to create a new instance of 'PersonViewModel'");

            mockLogger.Clear();
            viewModelInstance.SetViewModelInstance(nestedModelPropertyName, differentNestedViewModelInstance);

            Assert.AreEqual(0, mockLogger.LoggedErrors.Count,
                $"No errors should be logged when replacing with a different view model type. Logged errors: {string.Join(", ", mockLogger.LoggedErrors)}");

        }

        [UnityTest]
        public IEnumerator NestedViewModelInstance_CanBeReusedAcrossWidgets()
        {
            DataBindingTestAsset testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);

            GameObject secondWidgetObject = new GameObject("SecondRiveWidget");
            RiveWidget secondWidget = secondWidgetObject.AddComponent<RiveWidget>();
            secondWidget.transform.SetParent(m_panel.WidgetContainer, false);

            GameObject thirdWidgetObject = new GameObject("ThirdRiveWidget");
            RiveWidget thirdWidget = thirdWidgetObject.AddComponent<RiveWidget>();
            thirdWidget.transform.SetParent(m_panel.WidgetContainer, false);

            try
            {
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                secondWidget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(secondWidget);

                thirdWidget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(thirdWidget);

                var firstViewModelInstance = m_widget.StateMachine.ViewModelInstance;
                var secondViewModelInstance = secondWidget.StateMachine.ViewModelInstance;
                var thirdViewModelInstance = thirdWidget.StateMachine.ViewModelInstance;

                Assert.IsNotNull(firstViewModelInstance, "First widget should have a view model instance");
                Assert.IsNotNull(secondViewModelInstance, "Second widget should have a view model instance");
                Assert.IsNotNull(thirdViewModelInstance, "Third widget should have a view model instance");

                // Create a shared nested view model instance
                string nestedViewModelTypeName = "DrinkViewModel";
                var viewModelType = m_widget.File.GetViewModelByName(nestedViewModelTypeName);
                Assert.IsNotNull(viewModelType, $"View model type '{nestedViewModelTypeName}' should exist");

                var sharedNestedViewModelInstance = viewModelType.CreateInstance();
                Assert.IsNotNull(sharedNestedViewModelInstance, $"Should be able to create a '{nestedViewModelTypeName}' instance");

                // Set up a test property on the shared instance
                string testPropertyName = "name";
                var sharedStringProp = sharedNestedViewModelInstance.GetProperty<ViewModelInstanceStringProperty>(testPropertyName);
                Assert.IsNotNull(sharedStringProp, $"Property '{testPropertyName}' should exist");

                string initialValue = "Shared Drink";
                sharedStringProp.Value = initialValue;

                int callbackCount = 0;

                // Add callback on the shared instance
                sharedStringProp.OnValueChanged += (value) =>
                {
                    callbackCount++;
                };

                // Replace nested view model in all widgets with the shared instance
                string nestedModelPropertyName = "favDrink";

                var initialFirstNestedViewModelInstance = firstViewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);
                var initialSecondNestedViewModelInstance = secondViewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);
                var initialThirdNestedViewModelInstance = thirdViewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);

                firstViewModelInstance.SetViewModelInstance(nestedModelPropertyName, sharedNestedViewModelInstance);
                secondViewModelInstance.SetViewModelInstance(nestedModelPropertyName, sharedNestedViewModelInstance);
                thirdViewModelInstance.SetViewModelInstance(nestedModelPropertyName, sharedNestedViewModelInstance);

                // Verify replacement worked
                var firstNestedViewModelInstance = firstViewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);
                var secondNestedViewModelInstance = secondViewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);
                var thirdNestedViewModelInstance = thirdViewModelInstance.GetProperty<ViewModelInstance>(nestedModelPropertyName);

                Assert.IsNotNull(firstNestedViewModelInstance, "First widget should have the nested view model");
                Assert.IsNotNull(secondNestedViewModelInstance, "Second widget should have the nested view model");
                Assert.IsNotNull(thirdNestedViewModelInstance, "Third widget should have the nested view model");

                Assert.AreNotSame(initialFirstNestedViewModelInstance, firstNestedViewModelInstance,
                    "First widget should have a different nested view model instance after replacement");
                Assert.AreNotSame(initialSecondNestedViewModelInstance, secondNestedViewModelInstance,
                    "Second widget should have a different nested view model instance after replacement");
                Assert.AreNotSame(initialThirdNestedViewModelInstance, thirdNestedViewModelInstance,
                    "Third widget should have a different nested view model instance after replacement");

                // Verify they are all the SAME instance.  We don't want different C# class instances for the same native pointer.
                Assert.AreSame(sharedNestedViewModelInstance, firstNestedViewModelInstance,
                    "First widget should have the same shared instance");
                Assert.AreSame(sharedNestedViewModelInstance, secondNestedViewModelInstance,
                    "Second widget should have the same shared instance");
                Assert.AreSame(sharedNestedViewModelInstance, thirdNestedViewModelInstance,
                    "Third widget should have the same shared instance");

                Assert.AreSame(firstNestedViewModelInstance, secondNestedViewModelInstance,
                    "First and second widgets should have the same instance");
                Assert.AreSame(secondNestedViewModelInstance, thirdNestedViewModelInstance,
                    "Second and third widgets should have the same instance");

                string newValue = "Updated Shared Drink";
                sharedStringProp.Value = newValue;

                // Process callbacks for ALL widgets. This is equivalent to Advance() happening on all widgets.

                yield return null;

                // Verify callback only fired once despite being in three widgets
                Assert.AreEqual(1, callbackCount,
                    "Callback should only be triggered once despite being used in three widgets");

                // Verify property values were updated in all widgets
                var firstProp = firstViewModelInstance.GetProperty<ViewModelInstanceStringProperty>(
                    $"{nestedModelPropertyName}/{testPropertyName}");
                var secondProp = secondViewModelInstance.GetProperty<ViewModelInstanceStringProperty>(
                    $"{nestedModelPropertyName}/{testPropertyName}");
                var thirdProp = thirdViewModelInstance.GetProperty<ViewModelInstanceStringProperty>(
                    $"{nestedModelPropertyName}/{testPropertyName}");

                Assert.AreEqual(newValue, firstProp.Value, "Property value should be updated in first widget");
                Assert.AreEqual(newValue, secondProp.Value, "Property value should be updated in second widget");
                Assert.AreEqual(newValue, thirdProp.Value, "Property value should be updated in third widget");

                // Check that getting the property from different widgets returns the same instance
                Assert.IsTrue(ReferenceEquals(firstProp, secondProp), "Second widget should be the same instance as first widget");
                Assert.IsTrue(ReferenceEquals(secondProp, thirdProp), "Third widget should be the same instance as second widget");


                // Change from third widget and verify
                callbackCount = 0; // Reset counter
                thirdProp.Value = "Changed from third widget";

                yield return null;

                // Verify callback fired exactly once
                Assert.AreEqual(1, callbackCount, "Callback should fire exactly once when changed from third widget");

                // All widgets should have the updated value
                Assert.AreEqual(thirdProp.Value, firstProp.Value, "First widget value should match third widget");
                Assert.AreEqual(thirdProp.Value, secondProp.Value, "Second widget value should match third widget");

                // Change from first widget and verify
                callbackCount = 0; // Reset counter
                firstProp.Value = "Changed from first widget";

                // Only process callbacks on first widget
                yield return null;

                // Verify callback fired exactly once
                Assert.AreEqual(1, callbackCount, "Callback should fire exactly once when changed from first widget");

                // All widgets should have the updated value
                Assert.AreEqual(firstProp.Value, secondProp.Value, "Second widget value should match first widget");
                Assert.AreEqual(firstProp.Value, thirdProp.Value, "Third widget value should match first widget");
            }
            finally
            {
                // Clean up
                if (secondWidgetObject != null)
                {
                    Object.Destroy(secondWidgetObject);
                }

                if (thirdWidgetObject != null)
                {
                    Object.Destroy(thirdWidgetObject);
                }
            }
        }

        [UnityTest]
        public IEnumerator MultiplePropertyChanges_AllDetectedInSingleHandleCallbacks()
        {
            // Helper to add a property of specific type to test list. Returns true if successful
            bool CollectPropertyForTesting<T>(
               DataBindingTestAsset testAsset,
               ViewModelInstance viewModelInstance,
               List<(ViewModelInstancePrimitiveProperty, object, int)> testProps,
               ViewModelDataType dataType) where T : ViewModelInstancePrimitiveProperty
            {
                // Find a property of this type
                var propInfo = GetPropertyInfoOfType(testAsset, dataType).FirstOrDefault();
                if (propInfo == null) return false;

                var prop = viewModelInstance.GetProperty<T>(propInfo.Name);
                if (prop == null) return false;

                // Generate an appropriate test value
                object newValue = null;

                if (prop is ViewModelInstanceStringProperty)
                    newValue = $"Test_{Guid.NewGuid().ToString().Substring(0, 8)}";
                else if (prop is ViewModelInstanceNumberProperty)
                    newValue = UnityEngine.Random.Range(1f, 100f);
                else if (prop is ViewModelInstanceBooleanProperty boolProp)
                    newValue = !boolProp.Value;
                else if (prop is ViewModelInstanceColorProperty)
                    newValue = new Color32((byte)UnityEngine.Random.Range(0f, 1f), (byte)UnityEngine.Random.Range(0f, 1f), (byte)UnityEngine.Random.Range(0f, 1f), 1);
                else if (prop is ViewModelInstanceEnumProperty enumProp && enumProp.EnumValues.Count > 0)
                {
                    // Choose a different enum value if possible
                    int nextIndex = (enumProp.ValueIndex + 1) % enumProp.EnumValues.Count;
                    newValue = enumProp.EnumValues[nextIndex];
                }

                if (newValue != null)
                {
                    testProps.Add((prop, newValue, 0));
                    return true;
                }

                return false;
            }

            var testAssets = GetTestAssetInfo().Where(a =>
                           a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);
            foreach (var testAsset in testAssets)
            {
                Asset riveAsset = null;
                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Find properties of different types to test with. 
                var testProps = new List<(ViewModelInstancePrimitiveProperty Property, object NewValue, int CallbackCount)>();

                // Try to add one string property and one property of a different type
                CollectPropertyForTesting<ViewModelInstanceStringProperty>(testAsset, viewModelInstance, testProps, ViewModelDataType.String);

                // Try adding a different type of property if available. We want to verify that different types of properties can be changed and trigger callbacks
                if (!CollectPropertyForTesting<ViewModelInstanceNumberProperty>(testAsset, viewModelInstance, testProps, ViewModelDataType.Number))
                    if (!CollectPropertyForTesting<ViewModelInstanceBooleanProperty>(testAsset, viewModelInstance, testProps, ViewModelDataType.Boolean))
                        if (!CollectPropertyForTesting<ViewModelInstanceColorProperty>(testAsset, viewModelInstance, testProps, ViewModelDataType.Color))
                            CollectPropertyForTesting<ViewModelInstanceEnumProperty>(testAsset, viewModelInstance, testProps, ViewModelDataType.Enum);

                // Ensure we have at least two properties to test
                Assert.GreaterOrEqual(testProps.Count, 2,
                    $"Need at least two properties to test multiple callbacks in {testAsset.addressableAssetPath}");

                // Setup callbacks using generic OnValueChanged<T>
                for (int i = 0; i < testProps.Count; i++)
                {
                    int index = i;
                    var prop = testProps[i].Property;

                    if (prop is ViewModelInstanceStringProperty sp)
                        sp.OnValueChanged += (string _) =>
                        {
                            var current = testProps[index];
                            testProps[index] = (current.Property, current.NewValue, current.CallbackCount + 1);
                        };
                    else if (prop is ViewModelInstanceNumberProperty np)
                        np.OnValueChanged += (float _) =>
                        {
                            var current = testProps[index];
                            testProps[index] = (current.Property, current.NewValue, current.CallbackCount + 1);
                        };
                    else if (prop is ViewModelInstanceBooleanProperty bp)
                        bp.OnValueChanged += (bool _) =>
                        {
                            var current = testProps[index];
                            testProps[index] = (current.Property, current.NewValue, current.CallbackCount + 1);
                        };
                    else if (prop is ViewModelInstanceColorProperty cp)
                        cp.OnValueChanged += (UnityEngine.Color _) =>
                        {
                            var current = testProps[index];
                            testProps[index] = (current.Property, current.NewValue, current.CallbackCount + 1);
                        };
                    else if (prop is ViewModelInstanceEnumProperty ep)
                        ep.OnValueChanged += (string _) =>
                        {
                            var current = testProps[index];
                            testProps[index] = (current.Property, current.NewValue, current.CallbackCount + 1);
                        };
                }

                // Change property values
                foreach (var prop in testProps)
                {
                    if (prop.Property is ViewModelInstanceStringProperty stringProp)
                        stringProp.Value = (string)prop.NewValue;
                    else if (prop.Property is ViewModelInstanceNumberProperty numberProp)
                        numberProp.Value = (float)prop.NewValue;
                    else if (prop.Property is ViewModelInstanceBooleanProperty boolProp)
                        boolProp.Value = (bool)prop.NewValue;
                    else if (prop.Property is ViewModelInstanceColorProperty colorProp)
                        colorProp.Value = (Color32)prop.NewValue;
                    else if (prop.Property is ViewModelInstanceEnumProperty enumProp)
                        enumProp.Value = (string)prop.NewValue;
                }

                // Process callbacks once
                yield return null;

                // Verify all callbacks were triggered exactly once
                foreach (var prop in testProps)
                {
                    Assert.AreEqual(1, prop.CallbackCount,
                        $"Property callback should have been triggered once for {prop.Property.GetType().Name} in {testAsset.addressableAssetPath}");
                }
            }
        }



        // VIEW MODEL TESTS

        [UnityTest]
        public IEnumerator ViewModel_HasCorrectName()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModel = m_widget.Artboard.DefaultViewModel;
                Assert.IsNotNull(viewModel, $"DefaultViewModel should exist for asset {testAsset.addressableAssetPath}");

                // Check that the view model has a name
                Assert.IsFalse(string.IsNullOrEmpty(viewModel.Name),
                    $"ViewModel should have a name in {testAsset.addressableAssetPath}");
            }
        }

        [UnityTest]
        public IEnumerator ViewModel_HasCorrectProperties()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModel = m_widget.Artboard.DefaultViewModel;
                Assert.IsNotNull(viewModel, $"DefaultViewModel should exist for asset {testAsset.addressableAssetPath}");

                // Check that the view model has properties
                Assert.IsTrue(viewModel.Properties.Count > 0,
                    $"ViewModel should have properties in {testAsset.addressableAssetPath}");

                // Verify expected properties

                foreach (var vmodelinfo in testAsset.expectedViewModelsInFile)
                {
                    ViewModel currentViewModel = m_widget.File.GetViewModelByName(vmodelinfo.Name);
                    Assert.IsNotNull(currentViewModel, $"ViewModel '{vmodelinfo.Name}' should exist in {testAsset.addressableAssetPath}");

                    foreach (var expectedProperty in vmodelinfo.Properties)
                    {
                        var property = currentViewModel.Properties.FirstOrDefault(p => p.Name == expectedProperty.Name);

                        Assert.IsNotNull(property, $"Property '{expectedProperty.Name}' should exist in ViewModel '{viewModel.Name}' in {testAsset.addressableAssetPath}");
                        Assert.AreEqual(expectedProperty.Type, property.Type,
                            $"Property '{expectedProperty.Name}' should be of type '{expectedProperty.Type}' in ViewModel '{viewModel.Name}' in {testAsset.addressableAssetPath}");
                    }

                }

            }
        }

        [UnityTest]
        public IEnumerator ViewModel_CanCreateInstances()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModel = m_widget.Artboard.DefaultViewModel;
                Assert.IsNotNull(viewModel, $"DefaultViewModel should exist for asset {testAsset.addressableAssetPath}");

                var instance1 = viewModel.CreateInstance();
                Assert.IsNotNull(instance1, $"CreateInstance should return a valid instance in {testAsset.addressableAssetPath}");

                var instance1ForCreateDefaultInstance = viewModel.CreateDefaultInstance();
                Assert.IsNotNull(instance1ForCreateDefaultInstance, $"CreateDefaultInstance should return a valid instance in {testAsset.addressableAssetPath}");

                // Just to be sure, let's create a third instance with CreateInstance() again, it should NOT be the same as the first one
                // This is a bit redundant, but it helps to ensure that the CreateInstance() method is not returning the same instance every time
                var instance3 = viewModel.CreateInstance();

                Assert.IsNotNull(instance3, $"CreateInstance should return a valid instance in {testAsset.addressableAssetPath}");

                // And lets do the same with CreateDefaultInstance...
                var instance2ForCreateDefaultInstance = viewModel.CreateDefaultInstance();

                Assert.IsNotNull(instance2ForCreateDefaultInstance, $"CreateDefaultInstance should return a valid instance in {testAsset.addressableAssetPath}");

                // Verify instances are different objects
                Assert.AreNotSame(instance1, instance1ForCreateDefaultInstance,
                    $"Different instance creation methods should return different objects in {testAsset.addressableAssetPath}");

                Assert.AreNotSame(instance1, instance3,
                    $"Calling CreateInstance() twice should return different objects in {testAsset.addressableAssetPath}");

                Assert.AreNotSame(instance1ForCreateDefaultInstance, instance2ForCreateDefaultInstance,
                    $"Calling CreateDefaultInstance() twice should return different objects in {testAsset.addressableAssetPath}");

            }
        }



        [UnityTest]
        public IEnumerator ViewModel_InstanceNamesAndCount_AreCorrect()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                // Loop through each expected view model
                foreach (var vmodelinfo in testAsset.expectedViewModelsInFile)
                {
                    var viewModel = m_widget.File.GetViewModelByName(vmodelinfo.Name);
                    Assert.IsNotNull(viewModel, $"ViewModel '{vmodelinfo.Name}' should exist in {testAsset.addressableAssetPath}");

                    // Check that the instance count is correct
                    Assert.AreEqual(vmodelinfo.InstanceNames.Length, viewModel.InstanceCount,
                        $"ViewModel '{vmodelinfo.Name}' should have {vmodelinfo.InstanceNames.Length} instances in {testAsset.addressableAssetPath}");

                    // Check that the instance names are correct
                    Assert.AreEqual(vmodelinfo.InstanceNames.Length, viewModel.InstanceNames.Count,
                        $"ViewModel '{vmodelinfo.Name}' should have {vmodelinfo.InstanceNames.Length} instance names in {testAsset.addressableAssetPath}");

                    for (int i = 0; i < vmodelinfo.InstanceNames.Length; i++)
                    {
                        Assert.AreEqual(vmodelinfo.InstanceNames[i], viewModel.InstanceNames[i],
                            $"Instance name at index {i} should be '{vmodelinfo.InstanceNames[i]}' in ViewModel '{vmodelinfo.Name}' in {testAsset.addressableAssetPath}");
                    }
                }



            }
        }

        [UnityTest]
        public IEnumerator ViewModelInstance_Names_MatchDefinitionAndCreationSource()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);

                foreach (var vmodelinfo in testAsset.expectedViewModelsInFile)
                {
                    var viewModel = riveFile.GetViewModelByName(vmodelinfo.Name);
                    Assert.IsNotNull(viewModel, $"ViewModel '{vmodelinfo.Name}' should exist in {testAsset.addressableAssetPath}");

                    var blankInstance = viewModel.CreateInstance();
                    Assert.IsNotNull(blankInstance, $"Should create a blank instance of '{vmodelinfo.Name}'");
                    Assert.AreEqual(vmodelinfo.Name, blankInstance.ViewModelName,
                        $"Blank instance of '{vmodelinfo.Name}' should report that view model name in {testAsset.addressableAssetPath}");
                    Assert.AreEqual(string.Empty, blankInstance.Name,
                        $"Blank instance of '{vmodelinfo.Name}' should have an empty instance name in {testAsset.addressableAssetPath}");
                    blankInstance.Dispose();

                    var defaultInstance = viewModel.CreateDefaultInstance();
                    Assert.IsNotNull(defaultInstance, $"Should create a default instance of '{vmodelinfo.Name}'");
                    Assert.AreEqual(vmodelinfo.Name, defaultInstance.ViewModelName,
                        $"Default instance of '{vmodelinfo.Name}' should report that view model name in {testAsset.addressableAssetPath}");
                    CollectionAssert.Contains(vmodelinfo.InstanceNames, defaultInstance.Name,
                        $"Default instance of '{vmodelinfo.Name}' should use one of the editor instance names in {testAsset.addressableAssetPath}");
                    defaultInstance.Dispose();

                    foreach (var instanceName in vmodelinfo.InstanceNames)
                    {
                        if (string.IsNullOrEmpty(instanceName))
                        {
                            continue;
                        }

                        var namedInstance = viewModel.CreateInstanceByName(instanceName);
                        Assert.IsNotNull(namedInstance,
                            $"Should create instance '{instanceName}' of '{vmodelinfo.Name}' in {testAsset.addressableAssetPath}");
                        Assert.AreEqual(vmodelinfo.Name, namedInstance.ViewModelName,
                            $"Instance '{instanceName}' should report view model '{vmodelinfo.Name}' in {testAsset.addressableAssetPath}");
                        Assert.AreEqual(instanceName, namedInstance.Name,
                            $"Instance created as '{instanceName}' should report that name in {testAsset.addressableAssetPath}");
                        namedInstance.Dispose();
                    }
                }
            }
        }

        [UnityTest]
        public IEnumerator ViewModelInstance_Names_AreAvailableOnNestedAndListInstances()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var personViewModel = riveFile.GetViewModelByName("PersonViewModel");
            Assert.IsNotNull(personViewModel, "PersonViewModel should exist");

            var personInstance = personViewModel.CreateInstanceByName("Steve");
            Assert.IsNotNull(personInstance, "Should create the Steve instance");
            Assert.AreEqual("PersonViewModel", personInstance.ViewModelName);
            Assert.AreEqual("Steve", personInstance.Name);

            var nestedDrink = personInstance.GetViewModelInstanceProperty("favDrink");
            Assert.IsNotNull(nestedDrink, "favDrink nested instance should exist");
            Assert.AreEqual("DrinkViewModel", nestedDrink.ViewModelName);
            Assert.IsNotNull(nestedDrink.Name, "Nested instance name should not be null");

            personInstance.Dispose();

            Asset listAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_db_list_test,
                (asset) => listAsset = asset,
                () => Assert.Fail("Failed to load list test asset")
            );

            File listFile = LoadAndTrackFile(listAsset);
            m_widget.Load(listFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var listOwner = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(listOwner, "List owner instance should exist");
            Assert.IsFalse(string.IsNullOrEmpty(listOwner.ViewModelName),
                "List owner should report a view model name");

            var listProperty = listOwner.GetListProperty("items");
            Assert.IsNotNull(listProperty, "items list should exist");
            Assert.Greater(listProperty.Count, 0, "List should have at least one item");

            var listItem = listProperty.GetInstanceAt(0);
            Assert.IsNotNull(listItem, "List item instance should exist");
            Assert.AreEqual("TodoItem", listItem.ViewModelName);
            Assert.IsNotNull(listItem.Name, "List item instance name should not be null");
        }

        [UnityTest]
        public IEnumerator ViewModel_NewInstance_HasExpectedDefaultValues()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;
                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(m_widget);


                IReadOnlyList<ViewModel> viewModels = riveFile.ViewModels;
                Assert.IsTrue(viewModels.Count > 0,
                    $"File should have at least one view model to test default values in {testAsset.addressableAssetPath}");

                foreach (var viewModel in viewModels)
                {
                    // Create a fresh instance that should have default values
                    var viewModelInstance = viewModel.CreateInstance();
                    Assert.IsNotNull(viewModelInstance,
                        $"Should be able to create a new instance of '{viewModel.Name}'");

                    foreach (var property in viewModel.Properties)
                    {
                        switch (property.Type)
                        {
                            case ViewModelDataType.Number:
                                var numberProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(property.Name);
                                if (numberProp != null)
                                {
                                    Assert.AreEqual(0f, numberProp.Value,
                                        $"Number property '{property.Name}' should default to 0");
                                }
                                break;

                            case ViewModelDataType.String:
                                var stringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(property.Name);
                                if (stringProp != null)
                                {
                                    Assert.AreEqual(String.Empty, stringProp.Value,
                                        $"String property '{property.Name}' should default to empty string");
                                }
                                break;

                            case ViewModelDataType.Boolean:
                                var boolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>(property.Name);
                                if (boolProp != null)
                                {
                                    Assert.IsFalse(boolProp.Value,
                                        $"Boolean property '{property.Name}' should default to false");
                                }
                                break;

                            case ViewModelDataType.Color:
                                var colorProp = viewModelInstance.GetProperty<ViewModelInstanceColorProperty>(property.Name);
                                if (colorProp != null)
                                {
                                    // Default should be #000000FF (black with full alpha)
                                    UnityEngine.Color expectedColor = new UnityEngine.Color(0, 0, 0, 1);
                                    Assert.AreEqual(expectedColor.r, colorProp.Value.r, 0.01f,
                                        $"Color property '{property.Name}' red component should default to 0");
                                    Assert.AreEqual(expectedColor.g, colorProp.Value.g, 0.01f,
                                        $"Color property '{property.Name}' green component should default to 0");
                                    Assert.AreEqual(expectedColor.b, colorProp.Value.b, 0.01f,
                                        $"Color property '{property.Name}' blue component should default to 0");
                                    Assert.AreEqual(expectedColor.a, colorProp.Value.a, 0.01f,
                                        $"Color property '{property.Name}' alpha component should default to 1");

                                    Assert.AreEqual(0, colorProp.Value32.r,
                                        $"Color32 property '{property.Name}' red component should default to 0");
                                    Assert.AreEqual(0, colorProp.Value32.g,
                                        $"Color32 property '{property.Name}' green component should default to 0");
                                    Assert.AreEqual(0, colorProp.Value32.b,
                                        $"Color32 property '{property.Name}' blue component should default to 0");
                                    Assert.AreEqual(255, colorProp.Value32.a,
                                        $"Color32 property '{property.Name}' alpha component should default to 255");
                                }
                                break;

                            case ViewModelDataType.Enum:
                                var enumProp = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>(property.Name);
                                if (enumProp != null && enumProp.EnumValues.Count > 0)
                                {
                                    // Default should be the first value
                                    string firstEnumValue = enumProp.EnumValues[0];
                                    Assert.AreEqual(firstEnumValue, enumProp.Value,
                                        $"Enum property '{property.Name}' should default to the first value '{firstEnumValue}'");
                                    Assert.AreEqual(0, enumProp.ValueIndex,
                                        $"Enum property '{property.Name}' index should default to 0");
                                }
                                break;

                            case ViewModelDataType.Trigger:
                                var triggerProp = viewModelInstance.GetProperty<ViewModelInstanceTriggerProperty>(property.Name);
                                // We can only verify the trigger property exists, not its state
                                Assert.IsNotNull(triggerProp,
                                    $"Trigger property '{property.Name}' should exist");
                                break;

                            case ViewModelDataType.ViewModel:
                                // For fresh instances, nested view models should not be null
                                var nestedVMProp = viewModelInstance.GetProperty<ViewModelInstance>(property.Name);
                                Assert.IsNotNull(nestedVMProp,
                                    $"Nested view model property '{property.Name}' should not be null");
                                break;
                        }
                    }


                }
            }
        }

        [UnityTest]
        public IEnumerator DataBindingMode_Manual_DoesNotAutoBind()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);

                // Set data binding mode to Manual
                m_widget.BindingMode = Components.RiveWidget.DataBindingMode.Manual;

                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                // In Manual mode, the ViewModelInstance should not be automatically bound
                Assert.IsNull(m_widget.StateMachine.ViewModelInstance,
                    $"ViewModelInstance should be null in Manual mode for asset {testAsset.addressableAssetPath}");
            }
        }

        [UnityTest]
        public IEnumerator DataBindingMode_AutoBindDefault_BindsDefaultInstance()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);

                // Set data binding mode to AutoBindDefault
                m_widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindDefault;

                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                // Wait for loading to complete
                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                // In AutoBindDefault mode, the ViewModelInstance should be automatically bound
                Assert.IsNotNull(m_widget.StateMachine.ViewModelInstance,
                    $"ViewModelInstance should be automatically bound in AutoBindDefault mode for asset {testAsset.addressableAssetPath}");
            }
        }

        [UnityTest]
        public IEnumerator DataBindingMode_AutoBindSelected_BindsNamedInstance()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);

                // Load the file first to get the view model
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                string instanceName = m_widget.Artboard.DefaultViewModel.InstanceNames[0];


                // Set data binding mode to AutoBindSelected with the instance name
                m_widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindSelected;
                m_widget.ViewModelInstanceName = instanceName;

                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                // In AutoBindSelected mode, the ViewModelInstance should be automatically bound
                Assert.IsNotNull(m_widget.StateMachine.ViewModelInstance,
                    $"ViewModelInstance should be automatically bound in AutoBindSelected mode for asset {testAsset.addressableAssetPath}");
            }
        }

        [UnityTest]
        public IEnumerator DataBindingMode_AutoBindSelected_WithInvalidName_LogsError()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);

                mockLogger.Clear();

                // Set data binding mode to AutoBindSelected with an invalid name
                m_widget.BindingMode = Components.RiveWidget.DataBindingMode.AutoBindSelected;
                m_widget.ViewModelInstanceName = "NonExistentInstance";

                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);

                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                Assert.IsTrue(mockLogger.LoggedErrors.Count > 0,
                    $"Should log an error when using an invalid instance name in AutoBindSelected mode for asset {testAsset.addressableAssetPath}");
            }
        }

        [UnityTest]
        public IEnumerator ConvenienceMethods_ReturnSameResultAsGenericMethods()
        {
            foreach (var testAsset in GetTestAssetInfo())
            {
                Asset riveAsset = null;

                yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                    testAsset.addressableAssetPath,
                    (asset) => riveAsset = asset,
                    () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
                );

                File riveFile = LoadAndTrackFile(riveAsset);
                m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
                yield return RivePanelTestUtils.WaitForLoaded(m_widget);

                var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
                Assert.IsNotNull(viewModelInstance, $"ViewModelInstance should exist for asset {testAsset.addressableAssetPath}");

                // Test number property convenience method
                var numberPropInfo = GetPropertyInfoOfType(testAsset, ViewModelDataType.Number).FirstOrDefault();
                if (numberPropInfo != null)
                {
                    var genericNumberProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(numberPropInfo.Name);
                    var convenienceNumberProp = viewModelInstance.GetNumberProperty(numberPropInfo.Name);

                    Assert.IsNotNull(genericNumberProp, $"Number property '{numberPropInfo.Name}' should exist via generic method");
                    Assert.IsNotNull(convenienceNumberProp, $"Number property '{numberPropInfo.Name}' should exist via convenience method");
                    Assert.AreSame(genericNumberProp, convenienceNumberProp, $"Both methods should return the same instance for '{numberPropInfo.Name}'");
                }

                // Test boolean property convenience method
                var boolPropInfo = GetPropertyInfoOfType(testAsset, ViewModelDataType.Boolean).FirstOrDefault();
                if (boolPropInfo != null)
                {
                    var genericBoolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>(boolPropInfo.Name);
                    var convenienceBoolProp = viewModelInstance.GetBooleanProperty(boolPropInfo.Name);

                    Assert.IsNotNull(genericBoolProp, $"Boolean property '{boolPropInfo.Name}' should exist via generic method");
                    Assert.IsNotNull(convenienceBoolProp, $"Boolean property '{boolPropInfo.Name}' should exist via convenience method");
                    Assert.AreSame(genericBoolProp, convenienceBoolProp, $"Both methods should return the same instance for '{boolPropInfo.Name}'");
                }

                // Test string property convenience method
                var stringPropInfo = GetPropertyInfoOfType(testAsset, ViewModelDataType.String).FirstOrDefault();
                if (stringPropInfo != null)
                {
                    var genericStringProp = viewModelInstance.GetProperty<ViewModelInstanceStringProperty>(stringPropInfo.Name);
                    var convenienceStringProp = viewModelInstance.GetStringProperty(stringPropInfo.Name);

                    Assert.IsNotNull(genericStringProp, $"String property '{stringPropInfo.Name}' should exist via generic method");
                    Assert.IsNotNull(convenienceStringProp, $"String property '{stringPropInfo.Name}' should exist via convenience method");
                    Assert.AreSame(genericStringProp, convenienceStringProp, $"Both methods should return the same instance for '{stringPropInfo.Name}'");
                }

                // Test color property convenience method
                var colorPropInfo = GetPropertyInfoOfType(testAsset, ViewModelDataType.Color).FirstOrDefault();
                if (colorPropInfo != null)
                {
                    var genericColorProp = viewModelInstance.GetProperty<ViewModelInstanceColorProperty>(colorPropInfo.Name);
                    var convenienceColorProp = viewModelInstance.GetColorProperty(colorPropInfo.Name);

                    Assert.IsNotNull(genericColorProp, $"Color property '{colorPropInfo.Name}' should exist via generic method");
                    Assert.IsNotNull(convenienceColorProp, $"Color property '{colorPropInfo.Name}' should exist via convenience method");
                    Assert.AreSame(genericColorProp, convenienceColorProp, $"Both methods should return the same instance for '{colorPropInfo.Name}'");
                }

                // Test enum property convenience method
                var enumPropInfo = GetPropertyInfoOfType(testAsset, ViewModelDataType.Enum).FirstOrDefault();
                if (enumPropInfo != null)
                {
                    var genericEnumProp = viewModelInstance.GetProperty<ViewModelInstanceEnumProperty>(enumPropInfo.Name);
                    var convenienceEnumProp = viewModelInstance.GetEnumProperty(enumPropInfo.Name);

                    Assert.IsNotNull(genericEnumProp, $"Enum property '{enumPropInfo.Name}' should exist via generic method");
                    Assert.IsNotNull(convenienceEnumProp, $"Enum property '{enumPropInfo.Name}' should exist via convenience method");
                    Assert.AreSame(genericEnumProp, convenienceEnumProp, $"Both methods should return the same instance for '{enumPropInfo.Name}'");
                }

                // Test trigger property convenience method
                var triggerPropInfo = GetPropertyInfoOfType(testAsset, ViewModelDataType.Trigger).FirstOrDefault();
                if (triggerPropInfo != null)
                {
                    var genericTriggerProp = viewModelInstance.GetProperty<ViewModelInstanceTriggerProperty>(triggerPropInfo.Name);
                    var convenienceTriggerProp = viewModelInstance.GetTriggerProperty(triggerPropInfo.Name);

                    Assert.IsNotNull(genericTriggerProp, $"Trigger property '{triggerPropInfo.Name}' should exist via generic method");
                    Assert.IsNotNull(convenienceTriggerProp, $"Trigger property '{triggerPropInfo.Name}' should exist via convenience method");
                    Assert.AreSame(genericTriggerProp, convenienceTriggerProp, $"Both methods should return the same instance for '{triggerPropInfo.Name}'");
                }

                // Test view model property convenience method
                var viewModelPropInfo = GetPropertyInfoOfType(testAsset, ViewModelDataType.ViewModel).FirstOrDefault();
                if (viewModelPropInfo != null)
                {
                    var genericViewModelProp = viewModelInstance.GetProperty<ViewModelInstance>(viewModelPropInfo.Name);
                    var convenienceViewModelProp = viewModelInstance.GetViewModelInstanceProperty(viewModelPropInfo.Name);

                    Assert.IsNotNull(genericViewModelProp, $"ViewModel property '{viewModelPropInfo.Name}' should exist via generic method");
                    Assert.IsNotNull(convenienceViewModelProp, $"ViewModel property '{viewModelPropInfo.Name}' should exist via convenience method");
                    Assert.AreSame(genericViewModelProp, convenienceViewModelProp, $"Both methods should return the same instance for '{viewModelPropInfo.Name}'");
                }
            }
        }

        #region Disposed ViewModelInstance Tests

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_GetProperty_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            Assert.IsNotNull(viewModel, "PersonViewModel should exist");

            var viewModelInstance = viewModel.CreateInstance();
            Assert.IsNotNull(viewModelInstance, "Should be able to create ViewModelInstance");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => viewModelInstance.GetStringProperty("name"));
            Assert.Throws<ObjectDisposedException>(() => viewModelInstance.GetNumberProperty("age"));
            Assert.Throws<ObjectDisposedException>(() => viewModelInstance.GetBooleanProperty("agreedToTerms"));
            Assert.Throws<ObjectDisposedException>(() => viewModelInstance.GetColorProperty("favColor"));
            Assert.Throws<ObjectDisposedException>(() => viewModelInstance.GetEnumProperty("country"));
            Assert.Throws<ObjectDisposedException>(() => viewModelInstance.GetTriggerProperty("onFormSubmit"));
            Assert.Throws<ObjectDisposedException>(() => viewModelInstance.GetViewModelInstanceProperty("favDrink"));
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_SetViewModelInstance_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var drinkViewModel = riveFile.GetViewModelByName("DrinkViewModel");
            Assert.IsNotNull(drinkViewModel, "DrinkViewModel should exist");

            var personViewModel = riveFile.GetViewModelByName("PersonViewModel");
            Assert.IsNotNull(personViewModel, "PersonViewModel should exist");

            var personInstance = personViewModel.CreateInstance();
            Assert.IsNotNull(personInstance, "Should be able to create PersonViewModel instance");

            var drinkInstance = drinkViewModel.CreateInstance();
            Assert.IsNotNull(drinkInstance, "Should be able to create DrinkViewModel instance");

            personInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => personInstance.SetViewModelInstance("favDrink", drinkInstance));

            drinkInstance.Dispose();
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_StringPropertyAccess_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var stringProp = viewModelInstance.GetStringProperty("name");
            Assert.IsNotNull(stringProp, "String property 'name' should exist before disposal");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => { var _ = stringProp.Value; });
            Assert.Throws<ObjectDisposedException>(() => { stringProp.Value = "test"; });
        }

        [UnityTest]
        public IEnumerator StringProperty_SetValueToNull_DoesNotCrash()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var stringProp = viewModelInstance.GetStringProperty("name");
            Assert.IsNotNull(stringProp, "String property 'name' should exist");

            stringProp.Value = "initial value";
            Assert.AreEqual("initial value", stringProp.Value, "String property should have the set value");

            string nullValue = null;
            Assert.DoesNotThrow(() => { stringProp.Value = nullValue; },
                "Setting a string property to null should not crash");

            Assert.AreEqual(string.Empty, stringProp.Value,
                "String property set to null should read back as empty string");

            viewModelInstance.Dispose();
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_NumberPropertyAccess_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var numberProp = viewModelInstance.GetNumberProperty("age");
            Assert.IsNotNull(numberProp, "Number property 'age' should exist before disposal");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => { var _ = numberProp.Value; });
            Assert.Throws<ObjectDisposedException>(() => { numberProp.Value = 42f; });
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_BooleanPropertyAccess_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var boolProp = viewModelInstance.GetBooleanProperty("agreedToTerms");
            Assert.IsNotNull(boolProp, "Boolean property 'agreedToTerms' should exist before disposal");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => { var _ = boolProp.Value; });
            Assert.Throws<ObjectDisposedException>(() => { boolProp.Value = true; });
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_ColorPropertyAccess_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var colorProp = viewModelInstance.GetColorProperty("favColor");
            Assert.IsNotNull(colorProp, "Color property 'favColor' should exist before disposal");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => { var _ = colorProp.Value; });
            Assert.Throws<ObjectDisposedException>(() => { colorProp.Value = UnityEngine.Color.red; });
            Assert.Throws<ObjectDisposedException>(() => { var _ = colorProp.Value32; });
            Assert.Throws<ObjectDisposedException>(() => { colorProp.Value32 = new Color32(255, 0, 0, 255); });
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_EnumPropertyAccess_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var enumProp = viewModelInstance.GetEnumProperty("country");
            Assert.IsNotNull(enumProp, "Enum property 'country' should exist before disposal");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => { var _ = enumProp.Value; });
            Assert.Throws<ObjectDisposedException>(() => { enumProp.Value = "japan"; });
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_TriggerPropertyAccess_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var triggerProp = viewModelInstance.GetTriggerProperty("onFormSubmit");
            Assert.IsNotNull(triggerProp, "Trigger property 'onFormSubmit' should exist before disposal");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => triggerProp.Trigger());
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_ListPropertyAccess_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_db_list_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load list test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.Artboard.DefaultViewModel?.CreateInstance();
            Assert.IsNotNull(viewModelInstance, "Should be able to create ViewModelInstance");

            m_widget.StateMachine.BindViewModelInstance(viewModelInstance);

            var listProp = viewModelInstance.GetListProperty("items");
            Assert.IsNotNull(listProp, "List property 'items' should exist before disposal");

            var itemViewModel = riveFile.GetViewModelByName("TodoItem");
            Assert.IsNotNull(itemViewModel, "TodoItem ViewModel should exist");
            var itemInstance = itemViewModel.CreateInstance();
            Assert.IsNotNull(itemInstance, "Should be able to create TodoItem instance");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => { var _ = listProp.Count; });
            Assert.Throws<ObjectDisposedException>(() => listProp.GetInstanceAt(0));
            Assert.Throws<ObjectDisposedException>(() => listProp.Add(itemInstance));
            Assert.Throws<ObjectDisposedException>(() => listProp.Insert(itemInstance, 0));
            Assert.Throws<ObjectDisposedException>(() => listProp.Remove(itemInstance));
            Assert.Throws<ObjectDisposedException>(() => listProp.RemoveAt(0));
            Assert.Throws<ObjectDisposedException>(() => listProp.Swap(0, 1));

            itemInstance.Dispose();
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_SubscribingToCallback_ThrowsObjectDisposedException()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var stringProp = viewModelInstance.GetStringProperty("name");
            Assert.IsNotNull(stringProp, "String property 'name' should exist before disposal");

            var numberProp = viewModelInstance.GetNumberProperty("age");
            Assert.IsNotNull(numberProp, "Number property 'age' should exist before disposal");

            var triggerProp = viewModelInstance.GetTriggerProperty("onFormSubmit");
            Assert.IsNotNull(triggerProp, "Trigger property 'onFormSubmit' should exist before disposal");

            viewModelInstance.Dispose();

            Assert.Throws<ObjectDisposedException>(() => stringProp.OnValueChanged += (val) => { });
            Assert.Throws<ObjectDisposedException>(() => numberProp.OnValueChanged += (val) => { });
            Assert.Throws<ObjectDisposedException>(() => triggerProp.OnTriggered += () => { });
        }

        [UnityTest]
        public IEnumerator DisposedViewModelInstance_UnsubscribingFromCallback_DoesNotThrow()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_asset_databinding_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail("Failed to load data binding test asset")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            var viewModel = riveFile.GetViewModelByName("PersonViewModel");
            var viewModelInstance = viewModel.CreateInstance();

            var stringProp = viewModelInstance.GetStringProperty("name");
            Assert.IsNotNull(stringProp, "String property 'name' should exist before disposal");

            Action<string> stringHandler = (val) => { };
            stringProp.OnValueChanged += stringHandler;

            var triggerProp = viewModelInstance.GetTriggerProperty("onFormSubmit");
            Assert.IsNotNull(triggerProp, "Trigger property 'onFormSubmit' should exist before disposal");

            Action triggerHandler = () => { };
            triggerProp.OnTriggered += triggerHandler;

            viewModelInstance.Dispose();

            Assert.DoesNotThrow(() => stringProp.OnValueChanged -= stringHandler);
            Assert.DoesNotThrow(() => triggerProp.OnTriggered -= triggerHandler);
        }

        #endregion

        #region Callback Isolation

        /// <summary>
        /// Verifies that an exception thrown by one property's callback does not prevent
        /// other property callbacks from being invoked during the same flush cycle.
        /// </summary>
        [UnityTest]
        public IEnumerator Orchestrator_ExceptionInOneCallback_DoesNotPreventOtherCallbacksFromFiring()
        {
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Auto;

            var testAsset = GetTestAssetInfo().First(a =>
                a.addressableAssetPath == TestAssetReferences.riv_asset_databinding_test);

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                testAsset.addressableAssetPath,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {testAsset.addressableAssetPath}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile, testAsset.defaultArtboardName, testAsset.defaultStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            var viewModelInstance = m_widget.StateMachine.ViewModelInstance;
            Assert.IsNotNull(viewModelInstance, "ViewModelInstance should exist");

            var numberProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>("age");
            if (numberProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Number).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one number property");
                numberProp = viewModelInstance.GetProperty<ViewModelInstanceNumberProperty>(fallback.Name);
            }
            Assert.IsNotNull(numberProp, "Number property should exist");

            var boolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>("agreedToTerms");
            if (boolProp == null)
            {
                var fallback = GetPropertyInfoOfType(testAsset, ViewModelDataType.Boolean).FirstOrDefault();
                Assert.IsNotNull(fallback, "Expected at least one boolean property");
                boolProp = viewModelInstance.GetProperty<ViewModelInstanceBooleanProperty>(fallback.Name);
            }
            Assert.IsNotNull(boolProp, "Boolean property should exist");

            int healthyCallbackCount = 0;

            // Subscribe a throwing callback first, then a healthy one on a different property.
            numberProp.OnValueChanged += (_) =>
            {
                throw new InvalidOperationException("Intentional test exception in callback");
            };
            boolProp.OnValueChanged += (_) => healthyCallbackCount++;

            // Change both properties in the same frame.
            numberProp.Value = numberProp.Value + 1f;
            boolProp.Value = !boolProp.Value;


            yield return null;
            yield return null;

            Assert.IsTrue((mockLogger.LoggedExceptions.Count > 0 && mockLogger.LoggedExceptions[0] is InvalidOperationException), "Expected an exception to be logged from the throwing callback");


            Assert.AreEqual(1, healthyCallbackCount,
                "Healthy callback should still fire despite another callback throwing");
        }

        #endregion

        #region Global View Models

        private const string GlobalsLabelsViewModel = "Labels";
        private const string GlobalsCurrencyProperty = "currency";

        private const string NoMainArtboardName = "MainArtboard";
        private const string NoMainStateMachineName = "State Machine 1";
        private const string NoMainGlobalViewModel = "MyGlobalViewModel";
        private const string NoMainGlobalTextProperty = "text";
        private const string NoMainGlobalTextDefault = "My global string";

        /// <summary>
        /// Loads the globals test asset into the widget in Orchestrator mode. The widget's own
        /// bind back-fills a default instance into every global slot, so the globals are readable
        /// as soon as this returns.
        /// </summary>
        private IEnumerator LoadWidgetWithGlobals()
        {
            m_panel.UpdateMode = RivePanel.PanelUpdateMode.Auto;

            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_global_variables_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_global_variables_test}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);
        }

        [UnityTest]
        public IEnumerator DataBindingMode_AutoBindDefault_NoMainArtboard_BindsGlobalDefaults()
        {
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_global_debug_no_main_viewmodel,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_global_debug_no_main_viewmodel}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            CollectionAssert.Contains(riveFile.GlobalViewModelNames, NoMainGlobalViewModel);

            m_widget.BindingMode = RiveWidget.DataBindingMode.AutoBindDefault;
            m_widget.Load(riveFile, NoMainArtboardName, NoMainStateMachineName);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            Assert.IsFalse(m_widget.Artboard.HasDefaultViewModel,
                "This artboard is authored without a main view model.");
            Assert.IsNull(m_widget.Artboard.DefaultViewModel,
                "This artboard is authored without a main view model.");
            Assert.IsNull(m_widget.StateMachine.ViewModelInstance,
                "AutoBind should not invent a main instance when the artboard has none.");

            ViewModelInstance global = m_widget.StateMachine.GetGlobalViewModelInstance(NoMainGlobalViewModel);
            Assert.IsNotNull(global,
                "AutoBindDefault should still bind default instances for the file's globals.");

            var text = global.GetProperty<ViewModelInstanceStringProperty>(NoMainGlobalTextProperty);
            Assert.IsNotNull(text, $"Expected a string property named '{NoMainGlobalTextProperty}'.");
            Assert.AreEqual(NoMainGlobalTextDefault, text.Value);
        }

        [UnityTest]
        public IEnumerator DataBindingMode_AutoBindSelected_WithInvalidName_DoesNotBindWhenFileHasGlobals()
        {
            // AutoBindSelected + missing name must not call Bind(null), or globals would still
            // back-fill and hide the typo. Intentional null-main binds remain valid elsewhere.
            Asset riveAsset = null;
            yield return testAssetLoadingManager.LoadAssetCoroutine<Asset>(
                TestAssetReferences.riv_global_variables_test,
                (asset) => riveAsset = asset,
                () => Assert.Fail($"Failed to load asset at {TestAssetReferences.riv_global_variables_test}")
            );

            File riveFile = LoadAndTrackFile(riveAsset);
            Assert.Greater(riveFile.GlobalViewModelNames.Count, 0,
                "This regression only fires on files that declare global view models.");

            mockLogger.Clear();
            m_widget.BindingMode = RiveWidget.DataBindingMode.AutoBindSelected;
            m_widget.ViewModelInstanceName = "NonExistentInstance";
            m_widget.Load(riveFile);
            yield return RivePanelTestUtils.WaitForLoaded(m_widget);

            Assert.IsTrue(mockLogger.LoggedErrors.Count > 0,
                "AutoBindSelected with a missing instance name should still log an error.");
            Assert.IsNull(m_widget.StateMachine.ViewModelInstance,
                "A typo'd AutoBindSelected name must not autocreate a default main.");
            Assert.IsNull(m_widget.StateMachine.GetGlobalViewModelInstance(GlobalsLabelsViewModel),
                "A typo'd AutoBindSelected name must not bind/back-fill globals either.");
        }

        private ViewModelInstance CreateLabelsInstance(string instanceName = null)
        {
            ViewModel viewModel = m_widget.File.GetViewModelByName(GlobalsLabelsViewModel);
            Assert.IsNotNull(viewModel, $"Expected a view model named '{GlobalsLabelsViewModel}'.");

            ViewModelInstance instance = instanceName == null
                ? viewModel.CreateDefaultInstance()
                : viewModel.CreateInstanceByName(instanceName);
            Assert.IsNotNull(instance, $"Failed to create instance '{instanceName ?? "(default)"}'.");
            return instance;
        }

        [UnityTest]
        public IEnumerator GlobalViewModelInstance_Orchestrator_FiresCallbackOnPropertyChange()
        {
            yield return LoadWidgetWithGlobals();

            ViewModelInstance labels = m_widget.StateMachine.GetGlobalViewModelInstance(GlobalsLabelsViewModel);
            Assert.IsNotNull(labels, "Loading the widget should have filled in the Labels global.");

            var currency = labels.GetProperty<ViewModelInstanceStringProperty>(GlobalsCurrencyProperty);
            Assert.IsNotNull(currency, $"Expected a string property named '{GlobalsCurrencyProperty}'.");

            int callbackCount = 0;
            string observedValue = null;
            currency.OnValueChanged += (value) =>
            {
                callbackCount++;
                observedValue = value;
            };

            currency.Value = "ZAR";

            // One full scheduling cycle plus a spare frame, so a duplicate delivery would show up.
            yield return null;
            yield return null;

            Assert.AreEqual(1, callbackCount,
                "A property on a global view model should raise exactly one callback per change.");
            Assert.AreEqual("ZAR", observedValue);
        }

        [UnityTest]
        public IEnumerator GlobalViewModelInstance_Orchestrator_FiresCallbackForReboundInstance()
        {
            yield return LoadWidgetWithGlobals();

            ViewModelInstance usLabels = CreateLabelsInstance("US");

            // Reuse the widget's own main instance so the rebind swaps the global and nothing else.
            Assert.IsTrue(m_widget.StateMachine.BindViewModelInstance(
                m_widget.StateMachine.ViewModelInstance,
                new Dictionary<string, ViewModelInstance> { { GlobalsLabelsViewModel, usLabels } }));

            var currency = usLabels.GetProperty<ViewModelInstanceStringProperty>(GlobalsCurrencyProperty);
            Assert.IsNotNull(currency);

            int callbackCount = 0;
            currency.OnValueChanged += (_) => callbackCount++;

            currency.Value = currency.Value + " (rebound)";

            yield return null;
            yield return null;

            Assert.AreEqual(1, callbackCount,
                "Callbacks should track the global instance that was directly bound, not just the automatically assigned default.");

        }

        [UnityTest]
        public IEnumerator GlobalViewModelInstance_Orchestrator_FiresCallbackForEveryChange()
        {
            yield return LoadWidgetWithGlobals();

            ViewModelInstance labels = m_widget.StateMachine.GetGlobalViewModelInstance(GlobalsLabelsViewModel);
            Assert.IsNotNull(labels);

            var currency = labels.GetProperty<ViewModelInstanceStringProperty>(GlobalsCurrencyProperty);
            int callbackCount = 0;
            currency.OnValueChanged += (_) => callbackCount++;

            // Three separate changes across three frames, to check delivery keeps working rather
            // than firing once and going quiet.
            for (int i = 0; i < 3; i++)
            {
                currency.Value = $"cur{i}";
                yield return null;
                yield return null;
            }

            Assert.AreEqual(3, callbackCount,
                "Each change to a global's property should be delivered, not just the first.");
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator GlobalViewModelInstance_WidgetDestroyed_ReleasesNativeReferences()
        {
            yield return LoadWidgetWithGlobals();

            ViewModelInstance labels = CreateLabelsInstance();

            // 1 means the wrapper that created it is the only holder, so returning to 1 after the
            // widget goes away is the same as saying the widget handed everything back.
            Assert.AreEqual(1, labels.DebugNativeRefCount,
                "A newly created instance should be held only by the wrapper that created it.");

            Assert.IsTrue(m_widget.StateMachine.BindViewModelInstance(
                m_widget.StateMachine.ViewModelInstance,
                new Dictionary<string, ViewModelInstance> { { GlobalsLabelsViewModel, labels } }));

            Assert.Greater(labels.DebugNativeRefCount, 1,
                "Binding a global through the widget should take at least one native reference.");

            Object.Destroy(m_widgetObject);
            m_widgetObject = null;
            m_widget = null;

            // Destroy tears down the artboard and state machine over the following frame.
            yield return null;
            yield return null;

            Assert.AreEqual(1, labels.DebugNativeRefCount,
                "Destroying the widget should return every native reference it took on a bound global.");
        }
#endif

        #endregion
    }
}
