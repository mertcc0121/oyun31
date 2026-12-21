using System.Linq;
using LastLantern.Core.Boot;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Sahne akışı: Boot → Hub (Köz) → Run, build listesinde de bu sırayla.</summary>
    public class SceneFlowTests
    {
        [Test]
        public void Boot_OpensTheHubScene()
        {
            var config = Resources.Load<BootConfig>(BootConfig.ResourcePath);
            Assert.IsNotNull(config, "Resources altında BootConfig yok");
            Assert.AreEqual("Boot", config.bootSceneName);
            Assert.AreEqual(SceneNames.Hub, config.nextSceneName, "Boot'tan sonra Köz açılır");
        }

        [Test]
        public void BuildList_IsBootThenHubThenRun_AllEnabled()
        {
            var paths = EditorBuildSettings.scenes.Select(s => s.path).ToList();
            Assert.AreEqual(new[]
            {
                "Assets/_Game/Scenes/Boot.unity",
                "Assets/_Game/Scenes/Hub.unity",
                "Assets/_Game/Scenes/Run.unity",
            }, paths);
            Assert.IsTrue(EditorBuildSettings.scenes.All(s => s.enabled), "listedeki sahnelerin hepsi etkin olmalı");
        }
    }
}
