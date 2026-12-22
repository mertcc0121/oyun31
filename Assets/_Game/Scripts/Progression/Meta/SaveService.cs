using System.IO;
using UnityEngine;

namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Kaydı diske yazar ve okur: Application.persistentDataPath/save.json. Paket gerekmez.
    /// Bozuk ya da eski sürümlü kayıt yerine yedek, o da yoksa yeni kayıt döner; oyun hiçbir zaman açılmaz olmaz.
    /// Yol dışarıdan verilir; testler geçici dosya kullanır.
    /// Statikler Play Mode'a girerken otomatik temizlenmez: OverridePath'i yalnızca testler değiştirir ve geri alır.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class SaveService
    {
        public const string FileName = "save.json";
        private const string TempSuffix = ".tmp";
        private const string BackupSuffix = ".bak";

        /// <summary>
        /// Boş değilse kayıt bu yolda tutulur. Bot testi, geliştiricinin kendi kaydına dokunmamak için kullanır.
        /// </summary>
        public static string OverridePath { get; set; }

        public static string ActivePath
        {
            get
            {
                var overridePath = OverridePath;
                return string.IsNullOrEmpty(overridePath)
                    ? Path.Combine(Application.persistentDataPath, FileName)
                    : overridePath;
            }
        }

        /// <returns>Kayıt yoksa, bozuksa ya da sürümü uymuyorsa yeni (boş) kayıt.</returns>
        public static SaveData Load(string path)
        {
            var data = Read(path) ?? Read(path + BackupSuffix);
            return data ?? SaveData.Fresh();
        }

        public static void Save(string path, SaveData data)
        {
            data.version = SaveData.CurrentVersion;
            data.Normalize();

            // Önce geçici dosyaya yazılır, önceki kayıt yedeğe alınır, sonra asıl dosya üzerine yazılır.
            // Yazma sırasında uygulama kapanırsa asıl dosya bozuk kalabilir; o zaman yedek okunur.
            var temporary = path + TempSuffix;
            File.WriteAllText(temporary, JsonUtility.ToJson(data, true));
            var backup = path + BackupSuffix;
            if (File.Exists(path)) File.Copy(path, backup, true);
            File.Copy(temporary, path, true);
            File.Delete(temporary);
        }

        public static void Delete(string path)
        {
            DeleteFile(path);
            DeleteFile(path + BackupSuffix);
            DeleteFile(path + TempSuffix);
        }

        private static SaveData Read(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                if (data == null || data.version != SaveData.CurrentVersion) return null;
                data.Normalize();
                return data;
            }
            catch (System.Exception)
            {
                // Bozuk dosya: yedek ya da yeni kayıt denenecek.
                return null;
            }
        }

        private static void DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (System.Exception)
            {
                // Silinemeyen dosya bir sonraki yazışta üzerine yazılır.
            }
        }
    }
}
