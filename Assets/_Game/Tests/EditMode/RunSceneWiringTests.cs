using System.Collections.Generic;
using LastLantern.Combat.Boss;
using LastLantern.Combat.Hero;
using LastLantern.Core.Boot;
using LastLantern.Core.Health;
using LastLantern.Core.Lantern;
using LastLantern.Core.Rooms;
using LastLantern.Core.Run;
using LastLantern.Progression;
using LastLantern.UI;
using LastLantern.Visual;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Run ve Köz sahnelerinin bağlantıları: Systems ve Canvas üzerindeki bileşenlerin zorunlu alanları dolu olmalı.
    /// Boş bir bağlantı derleme hatası vermez; oyun o odaya ilk girildiğinde NullReferenceException olur
    /// (1.3d'de BossRoom.config sahne kurulumunda boş kalmıştı). DebugPanel'in düğmeleri sahneden sahneye
    /// değiştiği için denetim dışında bırakılır.
    /// </summary>
    public class RunSceneWiringTests
    {
        private const string RunScene = "Assets/_Game/Scenes/Run.unity";
        private const string HubScene = "Assets/_Game/Scenes/Hub.unity";

        [TestCase(typeof(TurnFlow))]
        [TestCase(typeof(RoomDirector))]
        [TestCase(typeof(BossRoom))]
        [TestCase(typeof(CampRoom))]
        [TestCase(typeof(HealthSystem))]
        [TestCase(typeof(PotionBelt))]
        [TestCase(typeof(RunWallet))]
        [TestCase(typeof(MineRoom))]
        [TestCase(typeof(ChestRoom))]
        [TestCase(typeof(CombatInput))]
        [TestCase(typeof(SceneFlow))]
        [TestCase(typeof(TurnRegen))]
        [TestCase(typeof(RunPreparation))]
        [TestCase(typeof(RunInfoHud))]
        [TestCase(typeof(RoomTimerHud))]
        [TestCase(typeof(OfferCardsUi))]
        [TestCase(typeof(RoomBanner))]
        [TestCase(typeof(ChestMinigameUi))]
        [TestCase(typeof(RunEndPanel))]
        [TestCase(typeof(BossHud))]
        [TestCase(typeof(CampPanel))]
        [TestCase(typeof(PotionButton))]
        [TestCase(typeof(RunPause))]
        [TestCase(typeof(PausePanel))]
        [TestCase(typeof(HpBarHud))]
        [TestCase(typeof(RoomBackdrop))]
        [TestCase(typeof(FogLayer))]
        [TestCase(typeof(ViewMotion))]
        [TestCase(typeof(LanternMask))]
        [TestCase(typeof(LowHpWarning))]
        public void Component_Exists_AndEveryReferenceIsAssigned(System.Type componentType)
        {
            AssertWired(RunScene, componentType);
        }

        [TestCase(typeof(SkillTreeScreen))]
        [TestCase(typeof(SmithScreen))]
        [TestCase(typeof(WalletHud))]
        public void HubComponent_Exists_AndEveryReferenceIsAssigned(System.Type componentType)
        {
            AssertWired(HubScene, componentType);
        }

        private static void AssertWired(string scenePath, System.Type componentType)
        {
            Scene scene = default;
            try
            {
                scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
                Component component = null;
                foreach (var found in Object.FindObjectsByType(componentType, FindObjectsInactive.Include))
                {
                    if (!(found is Component candidate) || candidate.gameObject.scene != scene) continue;
                    component = candidate;
                    break;
                }
                Assert.IsNotNull(component, $"{scenePath}: {componentType.Name} yok");

                var missing = new List<string>();
                var serialized = new SerializedObject(component);
                var property = serialized.GetIterator();
                var enter = true;
                while (property.NextVisible(enter))
                {
                    enter = false;
                    if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                    if (property.propertyPath == "m_Script") continue;
                    if (property.objectReferenceValue == null) missing.Add(property.propertyPath);
                }

                Assert.IsEmpty(missing, $"{componentType.Name}: boş bağlantı var (sahne dosyasında atanmamış)");
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
