using System;
using System.IO;
using LastLantern.Progression.Meta;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    public class SaveServiceTests
    {
        private string _path;
        private string _oldOverride;

        [SetUp]
        public void SetUp()
        {
            _oldOverride = SaveService.OverridePath;
            SaveService.OverridePath = null;
            _path = Path.Combine(Path.GetTempPath(), "lastlantern_save_test_" + Guid.NewGuid().ToString("N") + ".json");
        }

        [TearDown]
        public void TearDown()
        {
            SaveService.Delete(_path);
            SaveService.OverridePath = _oldOverride;
        }

        private static SaveData Sample()
        {
            var data = SaveData.Fresh();
            data.gold = 321;
            data.ore = 12;
            data.SetTreeLevel("beden", 3);
            data.SetTreeLevel("keskin", 7);
            data.swordLevel = 4;
            data.armorLevel = 2;
            data.bestTurn = 14;
            return data;
        }

        [Test]
        public void MissingFile_GivesFreshSave()
        {
            var data = SaveService.Load(_path);
            Assert.AreEqual(SaveData.CurrentVersion, data.version);
            Assert.AreEqual(0, data.gold);
            Assert.AreEqual(0, data.ore);
            Assert.AreEqual(0, data.swordLevel);
            Assert.AreEqual(0, data.armorLevel);
            Assert.AreEqual(0, data.TreeLevel("beden"));
        }

        [Test]
        public void Save_ThenLoad_ReturnsEverything()
        {
            SaveService.Save(_path, Sample());

            // Yeni servis çağrısı: uygulama kapatılıp açılmış gibi.
            var loaded = SaveService.Load(_path);
            Assert.AreEqual(SaveData.CurrentVersion, loaded.version);
            Assert.AreEqual(321, loaded.gold);
            Assert.AreEqual(12, loaded.ore);
            Assert.AreEqual(3, loaded.TreeLevel("beden"));
            Assert.AreEqual(7, loaded.TreeLevel("keskin"));
            Assert.AreEqual(4, loaded.swordLevel);
            Assert.AreEqual(2, loaded.armorLevel);
            Assert.AreEqual(14, loaded.bestTurn);
        }

        [Test]
        public void SecondSave_OverwritesTheFirst()
        {
            var first = Sample();
            SaveService.Save(_path, first);
            first.gold = 5;
            SaveService.Save(_path, first);

            Assert.AreEqual(5, SaveService.Load(_path).gold);
        }

        [Test]
        public void CorruptFile_GivesFreshSave()
        {
            File.WriteAllText(_path, "{ bu bir json değil");

            var loaded = SaveService.Load(_path);
            Assert.AreEqual(0, loaded.gold);
            Assert.AreEqual(0, loaded.TreeLevel("beden"));
        }

        [Test]
        public void CorruptMainFile_WithIntactBackup_RestoresBackup()
        {
            SaveService.Save(_path, Sample());
            var second = Sample();
            second.gold = 500;
            SaveService.Save(_path, second);
            File.WriteAllText(_path, "{ bozuk");

            Assert.AreEqual(321, SaveService.Load(_path).gold, "son iyi kayıt yedekten geri gelir");
        }

        [Test]
        public void OtherVersion_GivesFreshSave()
        {
            var data = Sample();
            data.version = SaveData.CurrentVersion + 1;
            File.WriteAllText(_path, JsonUtility.ToJson(data));

            Assert.AreEqual(0, SaveService.Load(_path).gold);
        }

        [Test]
        public void Delete_RemovesSaveBackupAndTemp()
        {
            SaveService.Save(_path, Sample());
            SaveService.Save(_path, Sample());
            File.WriteAllText(_path + ".tmp", "artık");

            SaveService.Delete(_path);

            Assert.IsFalse(File.Exists(_path));
            Assert.IsFalse(File.Exists(_path + ".bak"));
            Assert.IsFalse(File.Exists(_path + ".tmp"));
            Assert.AreEqual(0, SaveService.Load(_path).gold);
        }

        [Test]
        public void ActivePath_IsInPersistentDataPath_UnlessOverridden()
        {
            StringAssert.StartsWith(Application.persistentDataPath, SaveService.ActivePath);
            StringAssert.EndsWith(SaveService.FileName, SaveService.ActivePath);

            SaveService.OverridePath = _path;
            Assert.AreEqual(_path, SaveService.ActivePath);
        }

        [Test]
        public void TreeLevels_AreFoundById_NotByOrder()
        {
            var data = Sample();
            data.SetTreeLevel("olmayan", 0);
            Assert.AreEqual(0, data.TreeLevel("yok"));
            Assert.AreEqual(0, data.TreeLevel(null));
        }

        [Test]
        public void Normalize_RepairsMismatchedArrays_AndClamps()
        {
            var data = new SaveData
            {
                treeIds = new[] { "beden", "keskin" },
                treeLevels = new[] { 2 },
                gold = -5
            };
            data.Normalize();

            Assert.AreEqual(2, data.treeLevels.Length);
            Assert.AreEqual(2, data.TreeLevel("beden"));
            Assert.AreEqual(0, data.TreeLevel("keskin"));
            Assert.AreEqual(0, data.gold);
        }

        [Test]
        public void Clone_IsIndependent()
        {
            var original = Sample();
            var copy = original.Clone();
            copy.gold = 1;
            copy.SetTreeLevel("beden", 9);

            Assert.AreEqual(321, original.gold);
            Assert.AreEqual(3, original.TreeLevel("beden"));
            Assert.AreEqual(9, copy.TreeLevel("beden"));
            Assert.AreEqual(14, copy.bestTurn);
        }
    }
}
